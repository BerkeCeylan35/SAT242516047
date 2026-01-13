using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace OgretmenPerformansTakip.Extensions
{
    public static class Extensions_Enum
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            return enumValue.GetType()
                            .GetMember(enumValue.ToString())
                            .First()
                            .GetCustomAttribute<DisplayAttribute>()?
                            .GetName() ?? enumValue.ToString();
        }
    }
}