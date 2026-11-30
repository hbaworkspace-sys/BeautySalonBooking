
using System.Windows.Input;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Components.Review;

public partial class ReviewSectionView : ContentView
{
    public static readonly BindableProperty SectionProperty =
        BindableProperty.Create(
            nameof(Section),
            typeof(ReviewSectionModel),
            typeof(ReviewSectionView));

    public static readonly BindableProperty EditCommandProperty =
        BindableProperty.Create(
            nameof(EditCommand),
            typeof(ICommand),
            typeof(ReviewSectionView));

    public ReviewSectionModel? Section
    {
        get => (ReviewSectionModel?)GetValue(SectionProperty);
        set => SetValue(SectionProperty, value);
    }

    public ICommand? EditCommand
    {
        get => (ICommand?)GetValue(EditCommandProperty);
        set => SetValue(EditCommandProperty, value);
    }

    public ReviewSectionView()
    {
        InitializeComponent();
    }
}
