using Newtonsoft.Json;
using System.Data.Common;
using System.Text;

namespace HRBoxLibrary.Helper.Models
{
    public static class DalExtentionMethods
    {
        public static T ReadResult<T>(this DbDataReader reader)
        {
            bool isList = false;
            var jsonResult = new StringBuilder();
            while (reader.Read())
            {
                jsonResult.Append(reader.GetValue(0).ToString());
            }
            reader.Close();
            var json = jsonResult.ToString();
            if (typeof(T).Name == typeof(IEnumerable<>).Name
                || typeof(T).Name == typeof(List<>).Name)
            {
                isList = true;
            }

            if (isList && json?.Length == 0)
            {
                json = "[]";
            }
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
