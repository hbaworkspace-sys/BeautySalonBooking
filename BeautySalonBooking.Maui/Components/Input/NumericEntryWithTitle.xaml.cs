
using BeautySalonBooking.Maui.Common.Helpers;
using Icon = BeautySalonBooking.Maui.Resources;

namespace BeautySalonBooking.Maui.Components.Input;

public partial class NumericEntryWithTitle : ContentView
{
    public event EventHandler? TextChanging;
    public event EventHandler? Completed;

    private bool _isUpdatingText;

    public NumericEntryWithTitle()
    {
        InitializeComponent();

        UpdateGlyph();
        UpdateText();
        UpdatePlaceholder();
        UpdateReturnType();
        UpdateVisualState();
    }

    #region Glyph

    public string Glyph
    {
        get => (string)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public static readonly BindableProperty GlyphProperty =
        BindableProperty.Create(
            nameof(Glyph),
            typeof(string),
            typeof(NumericEntryWithTitle),
            Icon.IconSymbols.Person2,
            propertyChanged: OnGlyphChanged);

    private static void OnGlyphChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
            control.UpdateGlyph();
    }

    private void UpdateGlyph()
    {
        GlyphLabel.Text = Glyph;
    }

    #endregion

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
            typeof(NumericEntryWithTitle),
            string.Empty,
            propertyChanged: OnTitleChanged);

    private static void OnTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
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
            typeof(NumericEntryWithTitle),
            string.Empty,
            BindingMode.TwoWay,
            propertyChanged: OnTextChanged);

    private static void OnTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
            control.UpdateText();
    }

    private void UpdateText()
    {
        if (_isUpdatingText)
            return;

        SetEntryText(FormatForDisplay(Text));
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
            typeof(NumericEntryWithTitle),
            string.Empty,
            propertyChanged: OnPlaceholderChanged);

    private static void OnPlaceholderChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
            control.UpdatePlaceholder();
    }

    private void UpdatePlaceholder()
    {
        MainEntry.Placeholder = Placeholder;
    }

    #endregion

    #region ReturnType

    public ReturnType ReturnType
    {
        get => (ReturnType)GetValue(ReturnTypeProperty);
        set => SetValue(ReturnTypeProperty, value);
    }

    public static readonly BindableProperty ReturnTypeProperty =
        BindableProperty.Create(
            nameof(ReturnType),
            typeof(ReturnType),
            typeof(NumericEntryWithTitle),
            ReturnType.Next,
            propertyChanged: OnReturnTypeChanged);

    private static void OnReturnTypeChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
            control.UpdateReturnType();
    }

    private void UpdateReturnType()
    {
        MainEntry.ReturnType = ReturnType;
    }

    #endregion

    #region MaxLength

    public int MaxLength
    {
        get => (int)GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    public static readonly BindableProperty MaxLengthProperty =
        BindableProperty.Create(
            nameof(MaxLength),
            typeof(int),
            typeof(NumericEntryWithTitle),
            10);

    #endregion

    #region NumericType

    public NumericEntry.NumericMode NumericType
    {
        get => (NumericEntry.NumericMode)GetValue(NumericTypeProperty);
        set => SetValue(NumericTypeProperty, value);
    }

    public static readonly BindableProperty NumericTypeProperty =
        BindableProperty.Create(
            nameof(NumericType),
            typeof(NumericEntry.NumericMode),
            typeof(NumericEntryWithTitle),
            NumericEntry.NumericMode.None,
            propertyChanged: OnNumericTypeChanged);

    private static void OnNumericTypeChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
            control.UpdateText();
    }

    #endregion

    #region Text Changed

    private void MainEntry_TextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        if (_isUpdatingText)
            return;

        var input = e.NewTextValue ?? string.Empty;

        // حذف جداکننده هزارگان
        input = input.Replace(",", string.Empty);

        // تبدیل اعداد فارسی به انگلیسی
        input = NormalizeDigits(input);

        // اعتبارسنجی مقدار
        if (!IsValidInput(input))
        {
            SetEntryText(FormatForDisplay(e.OldTextValue));
            return;
        }

        // اعمال محدودیت طول روی مقدار خام
        if (MaxLength > 0 && input.Length > MaxLength)
            input = input[..MaxLength];

        // ذخیره مقدار خام
        if (Text != input)
            Text = input;

        // نمایش مقدار فرمت‌شده
        var displayText = FormatForDisplay(input);

        if (MainEntry.Text != displayText)
            SetEntryText(displayText);

        TextChanging?.Invoke(this, e);
    }

    #endregion

    #region Input Validation

    private static string NormalizeDigits(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var converter = new DigitConvertor();

        return converter.ToEnglish(value);
    }

    private bool IsValidInput(string value)
    {
        if (string.IsNullOrEmpty(value))
            return true;

        return NumericType switch
        {
            NumericEntry.NumericMode.None =>
                IsInteger(value),

            NumericEntry.NumericMode.Quantity =>
                IsInteger(value),

            NumericEntry.NumericMode.Price =>
                IsInteger(value),

            NumericEntry.NumericMode.Weight =>
                IsDecimal(value),

            _ => false
        };
    }

    private static bool IsInteger(string value)
    {
        return ulong.TryParse(value, out _);
    }

    private static bool IsDecimal(string value)
    {
        return decimal.TryParse(value, out _);
    }

    #endregion

    #region Formatting

    private string FormatForDisplay(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        if (NumericType != NumericEntry.NumericMode.Price)
            return value;

        return DigitConvertor.ToMoneyFormat(value);
    }

    private void SetEntryText(string value)
    {
        _isUpdatingText = true;

        try
        {
            MainEntry.Text = value;
            MainEntry.CursorPosition = value.Length;
        }
        finally
        {
            _isUpdatingText = false;
        }
    }

    #endregion

    #region Events

    private void MainEntry_Completed(
        object? sender,
        EventArgs e)
    {
        Completed?.Invoke(this, e);
    }

    #endregion

    #region Focus

    private void MainEntry_Focused(
        object? sender,
        FocusEventArgs e)
    {
        SelectAllText(MainEntry);
    }

    private void MainEntry_Unfocused(
        object? sender,
        FocusEventArgs e)
    {
    }

    public void Focus()
    {
        if (IsEnabled && !IsReadOnly)
            MainEntry.Focus();
    }

    public void Unfocus()
    {
        MainEntry.Unfocus();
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

    public int GetInt()
    {
        return int.TryParse(Text, out var value)
            ? value
            : 0;
    }

    public decimal GetDecimal()
    {
        return decimal.TryParse(Text, out var value)
            ? value
            : 0;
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

    #region Platform

    private static void SelectAllText(Entry entry)
    {
#if ANDROID

        if (entry.Handler?.PlatformView is Android.Widget.EditText editText)
        {
            editText.Post(() => editText.SelectAll());
        }

#elif WINDOWS

        if (entry.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.TextBox textBox)
        {
            textBox.SelectAll();
        }

#endif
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
            typeof(NumericEntryWithTitle),
            false,
            propertyChanged: OnStateChanged);

    private static void OnStateChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is NumericEntryWithTitle control)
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
            MainEntry.IsReadOnly = true;
            MainEntry.BackgroundColor = Color.FromArgb("#F5F2F4");
            MainEntry.TextColor = Color.FromArgb("#A29AA0");

            EntryBorder.BackgroundColor = Color.FromArgb("#F5F2F4");
            EntryBorder.Stroke = Color.FromArgb("#E4DDE1");

            TitleLabel.TextColor = Color.FromArgb("#9A9398");
            GlyphLabel.TextColor = Color.FromArgb("#AAA2A8");

            return;
        }

        if (IsReadOnly)
        {
            MainEntry.IsReadOnly = true;
            MainEntry.BackgroundColor = Colors.White;
            MainEntry.TextColor = Color.FromArgb("#77717A");

            EntryBorder.BackgroundColor = Colors.White;
            EntryBorder.Stroke = Color.FromArgb("#E6E0E4");

            TitleLabel.TextColor = Color.FromArgb("#8B848A");
            GlyphLabel.TextColor = Color.FromArgb("#AAA2A8");

            return;
        }

        MainEntry.IsReadOnly = false;
        MainEntry.BackgroundColor = Colors.White;
        MainEntry.TextColor = Colors.Gray;

        EntryBorder.BackgroundColor = Colors.White;
        EntryBorder.Stroke = Color.FromArgb("#EEE8ED");

        TitleLabel.TextColor = Color.FromArgb("#76534B");
        GlyphLabel.TextColor = Colors.Gray;
    }

    #endregion

    #region Gesture

    private void TapGestureRecognizer_Tapped(
        object sender,
        TappedEventArgs e)
    {
        if (IsEnabled && !IsReadOnly)
            MainEntry.Focus();
    }

    #endregion
}
