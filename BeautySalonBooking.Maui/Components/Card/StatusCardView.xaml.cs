using BeautySalonBooking.Maui.Common.Enums;

namespace BeautySalonBooking.Maui.Components.Card;

public partial class StatusCardView : ContentView
{
    public StatusCardView()
    {
        InitializeComponent();
        UpdateAll();
    }

    #region Bindable Properties

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(StatusCardView),
            string.Empty,
            propertyChanged: OnTitleChanged);

    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(
            nameof(Description),
            typeof(string),
            typeof(StatusCardView),
            string.Empty,
            propertyChanged: OnDescriptionChanged);

    public static readonly BindableProperty StatusTextProperty =
        BindableProperty.Create(
            nameof(StatusText),
            typeof(string),
            typeof(StatusCardView),
            string.Empty,
            propertyChanged: OnStatusTextChanged);

    public static readonly BindableProperty StatusTypeProperty =
        BindableProperty.Create(
            nameof(StatusType),
            typeof(StatusDisplayType),
            typeof(StatusCardView),
            StatusDisplayType.Neutral,
            propertyChanged: OnStatusTypeChanged);

    #endregion

    #region Properties

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string StatusText
    {
        get => (string)GetValue(StatusTextProperty);
        set => SetValue(StatusTextProperty, value);
    }

    public StatusDisplayType StatusType
    {
        get => (StatusDisplayType)GetValue(StatusTypeProperty);
        set => SetValue(StatusTypeProperty, value);
    }

    #endregion

    #region Property Changed

    private static void OnTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        ((StatusCardView)bindable).UpdateTitle();
    }

    private static void OnDescriptionChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        ((StatusCardView)bindable).UpdateDescription();
    }

    private static void OnStatusTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        ((StatusCardView)bindable).UpdateStatusText();
    }

    private static void OnStatusTypeChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        ((StatusCardView)bindable).UpdateStatusType();
    }

    #endregion

    #region Update Methods

    private void UpdateAll()
    {
        UpdateTitle();
        UpdateDescription();
        UpdateStatusText();
        UpdateStatusType();
    }

    private void UpdateTitle()
    {
        TitleLabel.Text = Title;
    }

    private void UpdateDescription()
    {
        DescriptionLabel.Text = Description;
    }

    private void UpdateStatusText()
    {
        StatusTextLabel.Text = StatusText;
    }

    private void UpdateStatusType()
    {
        var (icon, color, background) = StatusType switch
        {
            StatusDisplayType.Neutral =>
                ("○", Color.FromArgb("#827C77"), Color.FromArgb("#F1EFED")),

            StatusDisplayType.Pending =>
                ("◷", Color.FromArgb("#D97706"), Color.FromArgb("#FFF4DF")),

            StatusDisplayType.Processing =>
                ("◌", Color.FromArgb("#2563EB"), Color.FromArgb("#EAF2FF")),

            StatusDisplayType.Success =>
                ("✓", Color.FromArgb("#16A34A"), Color.FromArgb("#E8F7ED")),

            StatusDisplayType.Warning =>
                ("!", Color.FromArgb("#CA8A04"), Color.FromArgb("#FFF8DB")),

            StatusDisplayType.Error =>
                ("✕", Color.FromArgb("#DC2626"), Color.FromArgb("#FDECEC")),

            _ =>
                ("?", Color.FromArgb("#827C77"), Color.FromArgb("#F1EFED"))
        };

        StatusTextLabel.TextColor = color;
        StatusIconLabel.Text = icon;
        StatusIconLabel.TextColor = color;

        MainIconLabel.Text = icon;
        MainIconLabel.TextColor = color;

        IconContainer.BackgroundColor = background;

        Container.BackgroundColor = background.WithAlpha(0.35f);
        Container.Stroke = color.WithAlpha(0.25f);
    }

    #endregion
}