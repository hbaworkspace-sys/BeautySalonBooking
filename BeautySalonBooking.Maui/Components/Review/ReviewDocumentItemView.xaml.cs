
using System.Windows.Input;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Components.Review;

public partial class ReviewDocumentItemView : ContentView
{
    public static readonly BindableProperty DocumentProperty =
        BindableProperty.Create(
            nameof(Document),
            typeof(ReviewDocumentModel),
            typeof(ReviewDocumentItemView));

    public static readonly BindableProperty UploadCommandProperty =
        BindableProperty.Create(
            nameof(UploadCommand),
            typeof(ICommand),
            typeof(ReviewDocumentItemView));

    public ReviewDocumentModel? Document
    {
        get => (ReviewDocumentModel?)GetValue(DocumentProperty);
        set => SetValue(DocumentProperty, value);
    }

    public ICommand? UploadCommand
    {
        get => (ICommand?)GetValue(UploadCommandProperty);
        set => SetValue(UploadCommandProperty, value);
    }

    public ReviewDocumentItemView()
    {
        InitializeComponent();
    }
}
