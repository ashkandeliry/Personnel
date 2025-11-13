using Dapper;
using System.Data;
using System.Reflection;

namespace HRBoxLibrary.Helper.Models
{
    public static class DynamicParameterManager
    {
        public static DynamicParameters Create(object entity)
        {
            DynamicParameters parameters = new DynamicParameters();

            if (entity != null)
            {
                PropertyInfo[] properties = entity.GetType().GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    object val = property.GetValue(entity);
                    var name = property.Name;
                    if (!parameters.ParameterNames.Any(p => p == name))
                        parameters.Add(name, val);
                }
            }
            parameters.Add("@retVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
            return parameters;
        }
    }
}
