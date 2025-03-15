using System;
using System.Resources;

namespace NNPN.Framework.Helpers
{
    public sealed partial class ResourceHelpers
    {
        public static string GetResourceString(Type T, string ResouceName)
        {
            ResourceManager rm = new ResourceManager(T);
            string str = rm.GetString(ResouceName);

            if (string.IsNullOrEmpty(str))
            {
                return ResouceName;
            }
            else
            {
                return str;
            }
        }
    }
}