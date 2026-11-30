namespace BeautySalonBooking.Contracts.Common.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class PersianTitleAttribute : Attribute
{
    public string Title { get; }

    public PersianTitleAttribute(string title)
    {
        Title = title;
    }
}