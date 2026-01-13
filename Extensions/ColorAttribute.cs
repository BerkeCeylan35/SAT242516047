using System;

namespace OgretmenPerformansTakip.Extensions
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ColorAttribute : Attribute
    {
        public string ColorCode { get; private set; }

        public ColorAttribute(string colorCode)
        {
            ColorCode = colorCode;
        }
    }
}