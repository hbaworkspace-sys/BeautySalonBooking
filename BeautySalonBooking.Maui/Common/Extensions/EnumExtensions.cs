using BeautySalonBooking.Contracts.Common.Attributes;
using System.Reflection;

namespace BeautySalonBooking.Maui.Common.Extensions;

public static class EnumExtensions
{
    public static string GetPersianTitle(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());

        return field?
            .GetCustomAttribute<PersianTitleAttribute>()?
            .Title ?? value.ToString();
    }
}