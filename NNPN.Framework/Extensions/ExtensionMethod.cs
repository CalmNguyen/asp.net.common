using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;

namespace NNPN.Framework.Extensions
{
    public static class ExtensionMethod
    {
        public static int GetIntValue(this object value, int dfault = 0)
        {
            try
            {
                if (value != null)
                    return int.Parse(value.ToString());
            }
            catch
            {
            }
            return dfault;
        }

        public static decimal GetDecimalValue(this object value, decimal dfault = 0)
        {
            try
            {
                if (value != null)
                    return decimal.Parse(value.ToString());
            }
            catch
            {
            }
            return dfault;
        }

        public static string GetStringValue(this object value)
        {
            try
            {
                return value.ToString();
            }
            catch
            {
            }
            return string.Empty;
        }

        public static double GetDoubleValue(this object value, double dfault = 0)
        {
            try
            {
                if (value != null)
                    return double.Parse(value.ToString());
            }
            catch
            {
            }
            return dfault;
        }

        public static string GetStringFromDatetime(this object value, string format = "dd/mm/YY", string dfault = "")
        {
            try
            {
                if (value != null)
                    return DateTime.Parse(value.ToString()).ToString(format);
            }
            catch
            {
            }
            return dfault;
        }

        public static string GetImageNotFound(this object value, string path)
        {
            if (value == null)
            {
                return "~/assets/img/No_image_available.jpg";
            }

            return path + "/" + value.ToString();
        }

        static readonly string[] sizeUnit = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

        public static string GetSizeUnit(this long value)
        {
            if (value < 0) { return "-" + GetSizeUnit(-value); }

            int i = 0;
            decimal dValue = (decimal)value;
            while (Math.Round(dValue / 1024) >= 1)
            {
                dValue /= 1024;
                i++;
            }

            return string.Format("{0:n1} {1}", dValue, sizeUnit[i]);
        }


        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection properties =
                TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }

        public static IEnumerable<T> ConvertToIEnumerable<T>(this DataTable dt)
        {
            var columnNames = dt.Columns.Cast<DataColumn>()
                    .Select(c => c.ColumnName)
                    .ToList();
            var properties = typeof(T).GetProperties();
            return dt.AsEnumerable().Select(row =>
            {
                var objT = Activator.CreateInstance<T>();
                foreach (var pro in properties)
                {
                    if (columnNames.Contains(pro.Name))
                    {
                        PropertyInfo pI = objT.GetType().GetProperty(pro.Name);
                        pro.SetValue(objT, row[pro.Name] == DBNull.Value ? null : Convert.ChangeType(row[pro.Name], pI.PropertyType));
                    }
                }
                return objT;
            });
        }
    }
}