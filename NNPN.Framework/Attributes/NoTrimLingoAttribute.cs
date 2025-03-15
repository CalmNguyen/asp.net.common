using System;

namespace NNPN.Framework.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class NoTrimLingoAttribute : Attribute
    {
    }
}