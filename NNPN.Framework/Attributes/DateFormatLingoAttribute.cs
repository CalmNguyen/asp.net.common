using System;
using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class DateFormatLingoAttribute : DisplayFormatAttribute
    {
        public DateFormatLingoAttribute(string formatType = "dd/MM/yyyy")
        {
            ApplyFormatInEditMode = true;
            DataFormatString = "{0:" + formatType + "}";
        }
    }
}