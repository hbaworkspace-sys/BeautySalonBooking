using System.Windows.Input;

namespace BeautySalonBooking.Maui.Components.Card;

public partial class RoleSelectionCardView : ContentView
{
    public RoleSelectionCardView()
    {
        InitializeComponent();

        UpdateCardColor();
        UpdateSoftColor();
        UpdateAccentColor();
        UpdateTag();
        UpdateSymbol();
        UpdateTitle();
        UpdateDescription();
        UpdateFeatureOne();
        UpdateFeatureTwo();
        UpdateButtonText();
        UpdateCommand();
        UpdateCommandParameter();
    }

    #region Title
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnTitleChanged);

    private static void OnTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateTitle();
    }

    private void UpdateTitle()
    {
        TitleLabel.Text = Title;
    }

    #endregion


    #region Description

    public string? Description
    {
        get => (string?)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(
            nameof(Description),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnDescriptionChanged);

    private static void OnDescriptionChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateDescription();
    }

    private void UpdateDescription()
    {
        DescriptionLabel.Text = Description;
    }

    #endregion


    #region Feature One

    public string? FeatureOne
    {
        get => (string?)GetValue(FeatureOneProperty);
        set => SetValue(FeatureOneProperty, value);
    }

    public static readonly BindableProperty FeatureOneProperty =
        BindableProperty.Create(
            nameof(FeatureOne),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnFeatureOneChanged);

    private static void OnFeatureOneChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateFeatureOne();
    }

    private void UpdateFeatureOne()
    {
        FeatureOneLabel.Text = $"✓ {FeatureOne}";
    }

    #endregion


    #region Feature Two

    public string? FeatureTwo
    {
        get => (string?)GetValue(FeatureTwoProperty);
        set => SetValue(FeatureTwoProperty, value);
    }

    public static readonly BindableProperty FeatureTwoProperty =
        BindableProperty.Create(
            nameof(FeatureTwo),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnFeatureTwoChanged);

    private static void OnFeatureTwoChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateFeatureTwo();
    }

    private void UpdateFeatureTwo()
    {
        FeatureTwoLabel.Text = $"✓ {FeatureTwo}";
    }

    #endregion


    #region Tag

    public string? Tag
    {
        get => (string?)GetValue(TagProperty);
        set => SetValue(TagProperty, value);
    }

    public static readonly BindableProperty TagProperty =
        BindableProperty.Create(
            nameof(Tag),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnTagChanged);

    private static void OnTagChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateTag();
    }

    private void UpdateTag()
    {
        TagLabel.Text = Tag;
    }

    #endregion


    #region Button Text

    public string? ButtonText
    {
        get => (string?)GetValue(ButtonTextProperty);
        set => SetValue(ButtonTextProperty, value);
    }

    public static readonly BindableProperty ButtonTextProperty =
        BindableProperty.Create(
            nameof(ButtonText),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnButtonTextChanged);

    private static void OnButtonTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        ActionButton.Text = ButtonText;
    }

    #endregion


    #region Symbol

    public string? Symbol
    {
        get => (string?)GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    public static readonly BindableProperty SymbolProperty =
        BindableProperty.Create(
            nameof(Symbol),
            typeof(string),
            typeof(RoleSelectionCardView),
            default(string),
            propertyChanged: OnSymbolChanged);

    private static void OnSymbolChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateSymbol();
    }

    private void UpdateSymbol()
    {
        SymbolLabel.Text = Symbol;
    }

    #endregion


    #region Card Color

    public Color CardColor
    {
        get => (Color)GetValue(CardColorProperty);
        set => SetValue(CardColorProperty, value);
    }

    public static readonly BindableProperty CardColorProperty =
        BindableProperty.Create(
            nameof(CardColor),
            typeof(Color),
            typeof(RoleSelectionCardView),
            Colors.White,
            propertyChanged: OnCardColorChanged);

    private static void OnCardColorChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateCardColor();
    }

    private void UpdateCardColor()
    {
        CardBorder.BackgroundColor = CardColor;
    }

    #endregion


    #region Soft Color

    public Color SoftColor
    {
        get => (Color)GetValue(SoftColorProperty);
        set => SetValue(SoftColorProperty, value);
    }

    public static readonly BindableProperty SoftColorProperty =
        BindableProperty.Create(
            nameof(SoftColor),
            typeof(Color),
            typeof(RoleSelectionCardView),
            Colors.LightGray,
            propertyChanged: OnSoftColorChanged);

    private static void OnSoftColorChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateSoftColor();
    }

    private void UpdateSoftColor()
    {
        TagBorder.BackgroundColor = SoftColor;
        SymbolBorder.BackgroundColor = SoftColor;
    }

    #endregion


    #region Accent Color

    public Color AccentColor
    {
        get => (Color)GetValue(AccentColorProperty);
        set => SetValue(AccentColorProperty, value);
    }

    public static readonly BindableProperty AccentColorProperty =
        BindableProperty.Create(
            nameof(AccentColor),
            typeof(Color),
            typeof(RoleSelectionCardView),
            Colors.Black,
            propertyChanged: OnAccentColorChanged);

    private static void OnAccentColorChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateAccentColor();
    }

    private void UpdateAccentColor()
    {
        TagLabel.TextColor = AccentColor;
        SymbolLabel.TextColor = AccentColor;
        ActionButton.BackgroundColor = AccentColor;
    }

    #endregion


    #region Command

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(RoleSelectionCardView),
            default(ICommand),
            propertyChanged: OnCommandChanged);

    private static void OnCommandChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateCommand();
    }

    private void UpdateCommand()
    {
        ActionButton.Command = Command;
    }

    #endregion


    #region Command Parameter

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(RoleSelectionCardView),
            default(object),
            propertyChanged: OnCommandParameterChanged);

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    private static void OnCommandParameterChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not RoleSelectionCardView control)
            return;

        control.UpdateCommandParameter();
    }

    private void UpdateCommandParameter()
    {
        ActionButton.CommandParameter = CommandParameter;
    }
    #endregion


    #region Button Click

    private void OnActionButtonClicked(
        object sender,
        EventArgs e)
    {
        if (Command?.CanExecute(CommandParameter) == true)
        {
            Command.Execute(CommandParameter);
        }
    }

    #endregion
}
