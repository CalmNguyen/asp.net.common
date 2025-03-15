using System;
using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class StringLengthLingoAttribute : StringLengthAttribute
    {
        public StringLengthLingoAttribute(int min = 6, int max = 200)
            : base(maximumLength: max)
        {
            this.MinimumLength = min;
        }
    }
}