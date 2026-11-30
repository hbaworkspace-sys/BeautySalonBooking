namespace BeautySalonBooking.Maui.Components.Input;

public partial class FormFieldView : ContentView
{
    public event EventHandler<TextChangedEventArgs>? TextChanging;
    public event EventHandler? Completed;

    public FormFieldView()
    {
        InitializeComponent();

        UpdateLabel();
        UpdatePlaceholder();
        UpdateText();
        UpdateIsOptional();
        UpdateKeyboard();
    }

    #region Label

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public static readonly BindableProperty LabelProperty =
        BindableProperty.Create(
            nameof(Label),
            typeof(string),
            typeof(FormFieldView),
            string.Empty,
            propertyChanged: OnLabelChanged);

    private static void OnLabelChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FormFieldView control)
            control.UpdateLabel();
    }

    private void UpdateLabel()
    {
        LabelView.Text = Label;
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
            typeof(FormFieldView),
            string.Empty,
            propertyChanged: OnPlaceholderChanged);

    private static void OnPlaceholderChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FormFieldView control)
            control.UpdatePlaceholder();
    }

    private void UpdatePlaceholder()
    {
        MainEntry.Placeholder = Placeholder;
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
            typeof(FormFieldView),
            string.Empty,
            BindingMode.TwoWay,
            propertyChanged: OnTextChanged);

    private static void OnTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FormFieldView control)
            control.UpdateText();
    }

    private void UpdateText()
    {
        if (MainEntry.Text != Text)
            MainEntry.Text = Text;
    }

    #endregion

    #region IsOptional

    public bool IsOptional
    {
        get => (bool)GetValue(IsOptionalProperty);
        set => SetValue(IsOptionalProperty, value);
    }

    public static readonly BindableProperty IsOptionalProperty =
        BindableProperty.Create(
            nameof(IsOptional),
            typeof(bool),
            typeof(FormFieldView),
            false,
            propertyChanged: OnIsOptionalChanged);

    private static void OnIsOptionalChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FormFieldView control)
            control.UpdateIsOptional();
    }

    private void UpdateIsOptional()
    {
        OptionalLabel.IsVisible = IsOptional;
    }

    #endregion

    #region Keyboard

    public Keyboard Keyboard
    {
        get => (Keyboard)GetValue(KeyboardProperty);
        set => SetValue(KeyboardProperty, value);
    }

    public static readonly BindableProperty KeyboardProperty =
        BindableProperty.Create(
            nameof(Keyboard),
            typeof(Keyboard),
            typeof(FormFieldView),
            Keyboard.Default,
            propertyChanged: OnKeyboardChanged);

    private static void OnKeyboardChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FormFieldView control)
            control.UpdateKeyboard();
    }

    private void UpdateKeyboard()
    {
        MainEntry.Keyboard = Keyboard;
    }

    #endregion

    #region Events

    private void MainEntry_TextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        if (Text != e.NewTextValue)
            Text = e.NewTextValue ?? string.Empty;

        TextChanging?.Invoke(this, e);
    }

    private void MainEntry_Completed(
        object? sender,
        EventArgs e)
    {
        Completed?.Invoke(this, e);
    }

    #endregion

    #region Focus

    public void Focus()
    {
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