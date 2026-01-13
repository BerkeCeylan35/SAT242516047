using System;
using System.Reflection;
using System.ComponentModel;

namespace OgretmenPerformansTakip.Extensions
{
    public static class Extensions_PropertyInfo
    {
        public static string GetDescription(this PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<DescriptionAttribute>();
            return attribute != null ? attribute.Description : property.Name;
        }
    }
}