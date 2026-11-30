
namespace BeautySalonBooking.Maui.Components.Input;

public partial class EditorWithTitle : ContentView
{
    public event EventHandler? TextChanging;

    public EditorWithTitle()
    {
        InitializeComponent();

        UpdateTitle();
        UpdateText();
        UpdatePlaceholder();
        UpdateHeight();
        UpdateVisualState();
    }

    #region Title

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(EditorWithTitle),
            string.Empty,
            propertyChanged: OnTitleChanged);

    private static void OnTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is EditorWithTitle control)
            control.UpdateTitle();
    }

    private void UpdateTitle()
    {
        TitleLabel.Text = Title;
    }

    #endregion

    #region Text

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(
            nameof(Text),
            typeof(string),
            typeof(EditorWithTitle),
            string.Empty,
            BindingMode.TwoWay,
            propertyChanged: OnTextChanged);

    private static void OnTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is EditorWithTitle control)
            control.UpdateText();
    }

    private void UpdateText()
    {
        if (MainEditor.Text != Text)
            MainEditor.Text = Text;
    }

    private void MainEditor_TextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        if (Text != e.NewTextValue)
            Text = e.NewTextValue ?? string.Empty;

        TextChanging?.Invoke(this, e);
    }

    #endregion

    #region Placeholder

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(
            nameof(Placeholder),
            typeof(string),
            typeof(EditorWithTitle),
            string.Empty,
            propertyChanged: OnPlaceholderChanged);

    private static void OnPlaceholderChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is EditorWithTitle control)
            control.UpdatePlaceholder();
    }

    private void UpdatePlaceholder()
    {
        MainEditor.Placeholder = Placeholder;
    }

    #endregion

    #region Height

    public double EditorHeight
    {
        get => (double)GetValue(EditorHeightProperty);
        set => SetValue(EditorHeightProperty, value);
    }

    public static readonly BindableProperty EditorHeightProperty =
        BindableProperty.Create(
            nameof(EditorHeight),
            typeof(double),
            typeof(EditorWithTitle),
            105d,
            propertyChanged: OnHeightChanged);

    private static void OnHeightChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is EditorWithTitle control)
            control.UpdateHeight();
    }

    private void UpdateHeight()
    {
        MainEditor.HeightRequest = EditorHeight;
    }

    #endregion

    #region AutoSize

    public EditorAutoSizeOption AutoSize
    {
        get => (EditorAutoSizeOption)GetValue(AutoSizeProperty);
        set => SetValue(AutoSizeProperty, value);
    }

    public static readonly BindableProperty AutoSizeProperty =
        BindableProperty.Create(
            nameof(AutoSize),
            typeof(EditorAutoSizeOption),
            typeof(EditorWithTitle),
            EditorAutoSizeOption.TextChanges,
            propertyChanged: OnAutoSizeChanged);

    private static void OnAutoSizeChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is EditorWithTitle control)
            control.UpdateAutoSize();
    }

    private void UpdateAutoSize()
    {
        MainEditor.AutoSize = AutoSize;
    }

    #endregion

    #region State

    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public static readonly BindableProperty IsReadOnlyProperty =
        BindableProperty.Create(
            nameof(IsReadOnly),
            typeof(bool),
            typeof(EditorWithTitle),
            false,
            propertyChanged: OnStateChanged);

    private static void OnStateChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is EditorWithTitle control)
            control.UpdateVisualState();
    }

    protected override void OnPropertyChanged(string? propertyName)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == IsEnabledProperty.PropertyName)
            UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        if (!IsEnabled)
        {
            MainEditor.BackgroundColor = Color.FromArgb("#F5F2F4");
            MainEditor.TextColor = Color.FromArgb("#A29AA0");

            EditorBorder.BackgroundColor = Color.FromArgb("#F5F2F4");
            EditorBorder.Stroke = Color.FromArgb("#E4DDE1");

            TitleLabel.TextColor = Color.FromArgb("#9A9398");

            return;
        }

        if (IsReadOnly)
        {
            MainEditor.BackgroundColor = Colors.White;
            MainEditor.TextColor = Color.FromArgb("#77717A");

            EditorBorder.BackgroundColor = Colors.White;
            EditorBorder.Stroke = Color.FromArgb("#E6E0E4");

            TitleLabel.TextColor = Color.FromArgb("#8B848A");

            return;
        }

        MainEditor.BackgroundColor = Colors.Transparent;
        MainEditor.TextColor = Colors.Gray;

        EditorBorder.BackgroundColor = Colors.White;
        EditorBorder.Stroke = Color.FromArgb("#EEE8ED");

        TitleLabel.TextColor = Color.FromArgb("#76534B");
    }

    #endregion

    #region Focus

    private void TapGestureRecognizer_Tapped(
        object sender,
        TappedEventArgs e)
    {
        if (IsEnabled && !IsReadOnly)
            MainEditor.Focus();
    }

    public void Focus()
    {
        if (IsEnabled && !IsReadOnly)
            MainEditor.Focus();
    }

    public void Unfocus()
    {
        MainEditor.Unfocus();
    }

    #endregion

    #region Text Operations

    public void SetText(string? value)
    {
        Text = value ?? string.Empty;
    }

    public string GetText()
    {
        return Text ?? string.Empty;
    }

    public void Reset()
    {
        SetText(string.Empty);
        ClearError();
        Unfocus();
    }

    #endregion

    #region Error

    public void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    public void ClearError()
    {
        ErrorLabel.Text = string.Empty;
        ErrorLabel.IsVisible = false;
    }

    #endregion
}
