namespace BeautySalonBooking.Maui.Components.Indicator;

public partial class StepProgressView : ContentView
{
    public StepProgressView()
    {
        InitializeComponent();

        UpdateStepTitle();
        UpdateCounter();
        UpdateProgress();
    }

    #region Step Title

    public string? StepTitle
    {
        get => (string?)GetValue(StepTitleProperty);
        set => SetValue(StepTitleProperty, value);
    }

    public static readonly BindableProperty StepTitleProperty =
        BindableProperty.Create(
            nameof(StepTitle),
            typeof(string),
            typeof(StepProgressView),
            string.Empty,
            propertyChanged: OnStepTitleChanged);

    private static void OnStepTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not StepProgressView control)
            return;

        control.UpdateStepTitle();
    }

    private void UpdateStepTitle()
    {
        StepTitleLabel.Text = StepTitle;
    }

    #endregion

    #region Counter

    public string? Counter
    {
        get => (string?)GetValue(CounterProperty);
        set => SetValue(CounterProperty, value);
    }

    public static readonly BindableProperty CounterProperty =
        BindableProperty.Create(
            nameof(Counter),
            typeof(string),
            typeof(StepProgressView),
            string.Empty,
            propertyChanged: OnCounterChanged);

    private static void OnCounterChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not StepProgressView control)
            return;

        control.UpdateCounter();
    }

    private void UpdateCounter()
    {
        CounterLabel.Text = Counter;
    }

    #endregion

    #region Progress

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(
            nameof(Progress),
            typeof(double),
            typeof(StepProgressView),
            0d,
            propertyChanged: OnProgressChanged);

    private static void OnProgressChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not StepProgressView control)
            return;

        control.UpdateProgress();
    }

    private void UpdateProgress()
    {
        StepProgressBar.Progress = Math.Clamp(Progress, 0d, 1d);
    }

    #endregion
}