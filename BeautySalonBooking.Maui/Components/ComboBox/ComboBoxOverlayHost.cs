using Microsoft.Maui.Controls;
using Microsoft.Maui.Layouts;
using Microsoft.Maui.Graphics;

namespace BeautySalonBooking.Maui.Components.ComboBox;

[ContentProperty(nameof(MainContent))]
public class ComboBoxOverlayHost : ContentView
{
    private readonly Grid _root;
    private readonly AbsoluteLayout _overlay;

    private View? _mainContent;
    private View? _activePopup;

    public bool IsOpen { get; private set; }

    public View? MainContent
    {
        get => _mainContent;
        set
        {
            if (ReferenceEquals(_mainContent, value))
                return;

            if (_mainContent is not null)
                _root.Children.Remove(_mainContent);

            _mainContent = value;

            if (_mainContent is not null)
                _root.Children.Insert(0, _mainContent);
        }
    }

    public ComboBoxOverlayHost()
    {
        _root = new Grid();

        _overlay = new AbsoluteLayout
        {
            IsVisible = false,
            InputTransparent = false,
            BackgroundColor = Colors.Transparent,
            ZIndex = 1000
        };

        _root.Children.Add(_overlay);

        Content = _root;
    }

    public void Show(
        VisualElement anchor,
        View popup,
        double requestedHeight)
    {
        if (_root.Width <= 0 || _root.Height <= 0)
            return;

        Hide();

        var position = GetPosition(anchor);

        var width = Math.Min(anchor.Width, _root.Width);

        if (width <= 0)
            return;

        var x = Math.Clamp(
            position.X,
            0,
            Math.Max(0, _root.Width - width));

        var availableBelow = Math.Max(
            0,
            _root.Height - position.Y - anchor.Height);

        var availableAbove = Math.Max(0, position.Y);

        var openAbove =
            availableBelow < requestedHeight &&
            availableAbove > availableBelow;

        var availableHeight = openAbove
            ? availableAbove
            : availableBelow;

        var height = Math.Min(
            requestedHeight,
            availableHeight);

        if (height <= 0)
            return;

        var y = openAbove
            ? position.Y - height
            : position.Y + anchor.Height;

        var backdrop = new Grid
        {
            BackgroundColor = Colors.Transparent,
            InputTransparent = false
        };

        var tap = new TapGestureRecognizer();
        tap.Tapped += OnBackdropTapped;

        backdrop.GestureRecognizers.Add(tap);

        AbsoluteLayout.SetLayoutBounds(
            backdrop,
            new Rect(0, 0, 1, 1));

        AbsoluteLayout.SetLayoutFlags(
            backdrop,
            AbsoluteLayoutFlags.All);

        _overlay.Children.Add(backdrop);

        popup.WidthRequest = width;
        popup.HeightRequest = height;

        AbsoluteLayout.SetLayoutBounds(
            popup,
            new Rect(x, y, width, height));

        AbsoluteLayout.SetLayoutFlags(
            popup,
            AbsoluteLayoutFlags.None);

        _overlay.Children.Add(popup);

        _activePopup = popup;

        _overlay.IsVisible = true;
        IsOpen = true;
    }

    public void Hide()
    {
        if (!IsOpen && _overlay.Children.Count == 0)
            return;

        _overlay.Children.Clear();

        _overlay.IsVisible = false;

        _activePopup = null;

        IsOpen = false;
    }

    private void OnBackdropTapped(
        object? sender,
        TappedEventArgs e)
    {
        Hide();
    }

    private Point GetPosition(VisualElement element)
    {
        double x = 0;
        double y = 0;

        Element? current = element;

        while (current is VisualElement visual &&
               !ReferenceEquals(current, this))
        {
            x += visual.X + visual.TranslationX;
            y += visual.Y + visual.TranslationY;

            if (visual.Parent is ScrollView scrollView)
            {
                x -= scrollView.ScrollX;
                y -= scrollView.ScrollY;
            }

            current = visual.Parent;
        }

        return new Point(x, y);
    }
}
