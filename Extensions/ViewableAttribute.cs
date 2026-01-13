using System;

namespace OgretmenPerformansTakip.Extensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ViewableAttribute : Attribute
    {
        public bool IsVisible { get; set; }

        public ViewableAttribute(bool isVisible = true)
        {
            IsVisible = isVisible;
        }
    }
}