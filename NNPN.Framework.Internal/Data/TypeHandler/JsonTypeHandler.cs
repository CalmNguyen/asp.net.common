
using Dapper;
using Newtonsoft.Json;
using System.Data;

namespace NNPN.Framework.Internal.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class JsonTypeHandler : SqlMapper.ITypeHandler
    {
        public object Parse(Type destinationType, object value)
        {
            if (value == null)
                return null;
            return JsonConvert.DeserializeObject(value as string, destinationType);
        }

        public void SetValue(IDbDataParameter parameter, object value)
        {
            parameter.Value = JsonConvert.SerializeObject(value);
        }
    }
}
