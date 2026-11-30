namespace BeautySalonBooking.Maui.Common.Models;

public class EnumOption<T>
{
    public T Value { get; set; } = default!;

    public string Title { get; set; } = string.Empty;
}