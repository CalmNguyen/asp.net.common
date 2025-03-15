using System;
using System.ComponentModel;
using System.Configuration;
using System.Reflection;

namespace NNPN.Framework.Logging.Helpers
{
    internal static class LoggingHelpers
    {
        public static string GetDescription(this Enum element)
        {
            Type type = element.GetType();

            MemberInfo[] memberInfo = type.GetMember(element.ToString());

            if (memberInfo != null && memberInfo.Length > 0)
            {
                object[] attributes = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes != null && attributes.Length > 0)
                {
                    return ((DescriptionAttribute)attributes[0]).Description;
                }
            }

            return element.ToString();
        }

        public static string GetAppSetting(string keySetting)
        {
            return keySetting;//ConfigurationManager.AppSettings[keySetting];
        }
    }
}