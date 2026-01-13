using System;
using System.ComponentModel;
using System.Reflection;

namespace OgretmenPerformansTakip.Extensions
{
    public static class Extensions_Description
    {
        public static string GetDescription<T>(this T source)
        {
            if (source == null) return string.Empty;

            FieldInfo fi = source.GetType().GetField(source.ToString());
            if (fi == null) return source.ToString();

            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0) return attributes[0].Description;
            else return source.ToString();
        }
    }
}