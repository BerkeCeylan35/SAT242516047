using System;

namespace OgretmenPerformansTakip.Extensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class EditableAttribute : Attribute
    {
        public bool IsEditable { get; set; }

        public EditableAttribute(bool isEditable = true)
        {
            IsEditable = isEditable;
        }
    }
}