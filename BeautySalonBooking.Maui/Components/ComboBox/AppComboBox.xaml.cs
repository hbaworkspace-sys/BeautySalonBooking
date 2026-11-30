using Microsoft.Maui.Controls.Shapes;
using System.Collections;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows.Input;

namespace BeautySalonBooking.Maui.Components.ComboBox;

public partial class AppComboBox : ContentView
{
    private readonly ObservableCollection<object> _filteredItems = new();

    private CollectionView? _collectionView;
    private ComboBoxOverlayHost? _overlayHost;

    private bool _isInternalSelectionUpdate;

    #region Bindable Properties

    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(
            nameof(ItemsSource),
            typeof(IEnumerable),
            typeof(AppComboBox),
            propertyChanged: OnItemsSourceChanged);

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly BindableProperty SelectedItemProperty =
        BindableProperty.Create(
            nameof(SelectedItem),
            typeof(object),
            typeof(AppComboBox),
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnSelectedItemChanged);

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public static readonly BindableProperty SelectedValueProperty =
        BindableProperty.Create(
            nameof(SelectedValue),
            typeof(object),
            typeof(AppComboBox),
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnSelectedValueChanged);

    public object? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(
            nameof(Placeholder),
            typeof(string),
            typeof(AppComboBox),
            "Select an item",
            propertyChanged: OnDisplayPropertyChanged);

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public static readonly BindableProperty DisplayMemberPathProperty =
        BindableProperty.Create(
            nameof(DisplayMemberPath),
            typeof(string),
            typeof(AppComboBox),
            ".",
            propertyChanged: OnDisplayPropertyChanged);

    public string DisplayMemberPath
    {
        get => (string)GetValue(DisplayMemberPathProperty);
        set => SetValue(DisplayMemberPathProperty, value);
    }


    public static readonly BindableProperty ValueMemberPathProperty =
        BindableProperty.Create(
            nameof(ValueMemberPath),
            typeof(string),
            typeof(AppComboBox),
            null,
            propertyChanged: OnValueMemberPathChanged);


    public string? ValueMemberPath
    {
        get => (string?)GetValue(ValueMemberPathProperty);
        set => SetValue(ValueMemberPathProperty, value);
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(AppComboBox),
            null,
            propertyChanged: OnTitleChanged);

    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty IsSearchEnabledProperty =
        BindableProperty.Create(
            nameof(IsSearchEnabled),
            typeof(bool),
            typeof(AppComboBox),
            false);

    public bool IsSearchEnabled
    {
        get => (bool)GetValue(IsSearchEnabledProperty);
        set => SetValue(IsSearchEnabledProperty, value);
    }

    public static readonly BindableProperty MaxDropdownHeightProperty =
        BindableProperty.Create(
            nameof(MaxDropdownHeight),
            typeof(double),
            typeof(AppComboBox),
            250d);

    public double MaxDropdownHeight
    {
        get => (double)GetValue(MaxDropdownHeightProperty);
        set => SetValue(MaxDropdownHeightProperty, value);
    }

    public static readonly BindableProperty ErrorMessageProperty =
        BindableProperty.Create(
            nameof(ErrorMessage),
            typeof(string),
            typeof(AppComboBox),
            null,
            propertyChanged: OnErrorMessageChanged);

    public string? ErrorMessage
    {
        get => (string?)GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    public static readonly BindableProperty SelectedItemChangedCommandProperty =
        BindableProperty.Create(
            nameof(SelectedItemChangedCommand),
            typeof(ICommand),
            typeof(AppComboBox));

    public ICommand? SelectedItemChangedCommand
    {
        get => (ICommand?)GetValue(SelectedItemChangedCommandProperty);
        set => SetValue(SelectedItemChangedCommandProperty, value);
    }

    #endregion

    public AppComboBox()
    {
        InitializeComponent();

        SelectedLabel.Text = Placeholder;
        SelectedLabel.TextColor = Colors.Gray;

        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await ToggleDropdownAsync();

        SelectionBorder.GestureRecognizers.Add(tap);
    }

    #region Property Changed


    private static void OnItemsSourceChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        control.RefreshItems();

        if (control.SelectedValue is not null)
        {
            control.ResolveSelectedValue(control.SelectedValue);
        }
        else
        {
            control.UpdateSelectedDisplay();
            control.SynchronizeSelectedValue();
        }
    }



    private static void OnSelectedItemChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        control.UpdateSelectedDisplay();

        if (control._isInternalSelectionUpdate)
            return;

        control.SynchronizeSelectedValue();

        if (control.SelectedItemChangedCommand?.CanExecute(newValue) == true)
        {
            control.SelectedItemChangedCommand.Execute(newValue);
        }
    }

    private static void OnSelectedValueChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        if (control._isInternalSelectionUpdate)
            return;

        control.ResolveSelectedValue(newValue);
    }

    private static void OnValueMemberPathChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        if (control.SelectedValue is not null)
            control.ResolveSelectedValue(control.SelectedValue);
        else
            control.SynchronizeSelectedValue();
    }


    private static void OnDisplayPropertyChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        control.UpdateSelectedDisplay();
    }

    private static void OnTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        control.TitleLabel.Text = control.Title;
        control.TitleLabel.IsVisible =
            !string.IsNullOrWhiteSpace(control.Title);
    }

    private static void OnErrorMessageChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        var control = (AppComboBox)bindable;

        control.ErrorLabel.Text = control.ErrorMessage;
        control.ErrorLabel.IsVisible =
            !string.IsNullOrWhiteSpace(control.ErrorMessage);

        control.SelectionBorder.Stroke =
            control.ErrorLabel.IsVisible
                ? Colors.IndianRed
                : Color.FromArgb("#D8D3D0");
    }

    #endregion

    #region Selection


    private void ResolveSelectedValue(object? value)
    {
        if (string.IsNullOrWhiteSpace(ValueMemberPath))
            return;

        object? item = null;

        if (value is not null)
        {
            item = ItemsSource?
                .Cast<object>()
                .FirstOrDefault(x =>
                    Equals(
                        GetPropertyValue(x, ValueMemberPath),
                        value));
        }

        _isInternalSelectionUpdate = true;

        try
        {
            SelectedItem = item;
        }
        finally
        {
            _isInternalSelectionUpdate = false;
        }

        UpdateSelectedDisplay();
    }

    //private void SynchronizeSelectedValue()
    //{
    //    if (string.IsNullOrWhiteSpace(ValueMemberPath))
    //        return;

    //    var value = SelectedItem is null
    //        ? null
    //        : GetPropertyValue(SelectedItem, ValueMemberPath);

    //    _isInternalSelectionUpdate = true;

    //    try
    //    {
    //        SelectedValue = value;
    //    }
    //    finally
    //    {
    //        _isInternalSelectionUpdate = false;
    //    }
    //}



    private void UpdateSelectedDisplay()
    {
        if (SelectedItem is null)
        {
            SelectedLabel.Text = Placeholder;
            SelectedLabel.TextColor = Colors.Gray;
            return;
        }

        SelectedLabel.Text = GetDisplayText(SelectedItem);
        SelectedLabel.TextColor = Colors.Black;
    }

    private void SynchronizeSelectedValue()
    {
        if (SelectedItem is null)
        {
            _isInternalSelectionUpdate = true;
            SelectedValue = null;
            _isInternalSelectionUpdate = false;
            return;
        }

        if (string.IsNullOrWhiteSpace(ValueMemberPath))
            return;

        _isInternalSelectionUpdate = true;

        SelectedValue = GetPropertyValue(
            SelectedItem,
            ValueMemberPath);

        _isInternalSelectionUpdate = false;
    }

    private string GetDisplayText(object item)
    {
        if (string.IsNullOrWhiteSpace(DisplayMemberPath) ||
            DisplayMemberPath == ".")
            return item.ToString() ?? string.Empty;

        return GetPropertyValue(item, DisplayMemberPath)?.ToString()
               ?? string.Empty;
    }

    private object? GetPropertyValue(object item, string? propertyPath)
    {
        if (string.IsNullOrWhiteSpace(propertyPath))
            return null;

        object? current = item;

        foreach (var property in propertyPath.Split('.'))
        {
            if (current is null)
                return null;

            current = current.GetType()
                .GetProperty(property, BindingFlags.Public | BindingFlags.Instance)
                ?.GetValue(current);
        }

        return current;
    }

    #endregion

    #region Items

    private void RefreshItems()
    {
        _filteredItems.Clear();

        if (ItemsSource is null)
            return;

        foreach (var item in ItemsSource)
        {
            if (item is not null)
                _filteredItems.Add(item);
        }
    }

    private void FilterItems(string? searchText)
    {
        _filteredItems.Clear();

        if (ItemsSource is null)
            return;

        var items = ItemsSource.Cast<object>();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            items = items.Where(item =>
                GetDisplayText(item).Contains(
                    searchText.Trim(),
                    StringComparison.CurrentCultureIgnoreCase));
        }

        foreach (var item in items)
            _filteredItems.Add(item);
    }

    #endregion

    #region Dropdown


    private async Task ToggleDropdownAsync()
    {
        if (!IsEnabled)
            return;

        // Close current dropdown if it is open.
        if (_overlayHost?.IsOpen == true)
        {
            _overlayHost.Hide();
            _overlayHost = null;
            return;
        }

        _overlayHost = null;

        // Find the nearest OverlayHost.
        Element? parent = Parent;

        while (parent is not null &&
               parent is not ComboBoxOverlayHost)
        {
            parent = parent.Parent;
        }

        _overlayHost = parent as ComboBoxOverlayHost;

        if (_overlayHost is null)
        {
            System.Diagnostics.Debug.WriteLine(
                "AppComboBox must be inside ComboBoxOverlayHost.");

            return;
        }

        RefreshItems();

        if (_filteredItems.Count == 0)
            return;

        var popup = BuildDropdown();

        var popupHeight = Math.Min(
            MaxDropdownHeight,
            _filteredItems.Count * 48d +
            (IsSearchEnabled ? 56d : 0d) + 20d);

        await Task.Yield();

        if (_overlayHost is null ||
            !_overlayHost.IsVisible)
            return;

        _overlayHost.Show(
            this,
            popup,
            popupHeight);
    }

    private View BuildDropdown()
    {
        var container = new VerticalStackLayout
        {
            Spacing = 4,
            Padding = new Thickness(8, 8),
            BackgroundColor = Colors.White
        };

        if (IsSearchEnabled)
        {
            var searchEntry = new Entry
            {
                Placeholder = "Search...",
                FontSize = 13,
                ClearButtonVisibility = ClearButtonVisibility.WhileEditing
            };

            searchEntry.TextChanged += (_, e) =>
                FilterItems(e.NewTextValue);

            container.Children.Add(searchEntry);
        }

        _collectionView = new CollectionView
        {
            ItemsSource = _filteredItems,
            SelectionMode = SelectionMode.Single,
            ItemSizingStrategy = ItemSizingStrategy.MeasureFirstItem,
            VerticalScrollBarVisibility = ScrollBarVisibility.Never,
            ItemTemplate = new DataTemplate(() =>
            {
                var label = new Label
                {
                    FontSize = 14,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Fill,
                    Padding = new Thickness(12, 10),
                    LineBreakMode = LineBreakMode.TailTruncation
                };

                var path = string.IsNullOrWhiteSpace(DisplayMemberPath)
                    ? "."
                    : DisplayMemberPath;

                label.SetBinding(Label.TextProperty, path);

                return label;
            })
        };

        var searchHeight = IsSearchEnabled ? 56d : 0d;

        _collectionView.HeightRequest = Math.Min(
            _filteredItems.Count * 48d,
            Math.Max(48d, MaxDropdownHeight - searchHeight - 20d));

        _collectionView.SelectionChanged += OnItemSelected;

        container.Children.Add(_collectionView);

        return new Border
        {
            Stroke = Color.FromArgb("#E4DEDA"),
            StrokeThickness = 1,
            BackgroundColor = Colors.White,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 12
            },
            Padding = 0,
            Content = container
        };
    }

    private void OnItemSelected(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not object item)
            return;

        SelectedItem = item;

        _overlayHost?.Hide();
        _overlayHost = null;
    }

    #endregion
}
