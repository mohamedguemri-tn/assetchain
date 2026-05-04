using System.ComponentModel;
using System.Reflection;

namespace PFPME.Helpers.Enums
{
    public static class EnumExtensions
    {
        public static string ToDescription<TEnum>(this TEnum value)
            where TEnum : Enum
        {
            FieldInfo? fieldInfo = value.GetType().GetField(value.ToString());
            return fieldInfo?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? value.ToString();
        }
    }
}