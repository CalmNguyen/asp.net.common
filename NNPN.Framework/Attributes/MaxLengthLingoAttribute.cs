using System;
using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class MaxLengthLingoAttribute : StringLengthAttribute
    {
        public MaxLengthLingoAttribute(int max = 200)
            : base(max)
        {
        }
    }
}