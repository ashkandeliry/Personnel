using Dapper;
using System.Data;

namespace HRBoxLibrary.Helper.Models
{
    public class ExcutionParameters : DynamicParameters
    {
        public ExcutionParameters() : base()
        {
            AddRetVal();
        }
        public ExcutionParameters(object entity) : base(entity)
        {

            AddRetVal();
        }
        private void AddRetVal()
        {
            Add("@retVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
        }
        public int GetRetVal()
        {
            return Get<int>("@retVal");
        }
    }
}
