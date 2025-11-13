using Dapper;
using HRBoxLibrary.Helper.Models;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace HRBoxLibrary.Helper.QueryHelper
{
    public static class QueryHelper
    {
        private static SPResult<T> GetResult<T>(int returnValue, string errorMessage, T data)
        {
            var result = new SPResult<T>();
            result.data = data;

            if (returnValue == 0 || returnValue == 200 || returnValue == 201)
            {
                result.isSuccessful = true;
            }
            if (!string.IsNullOrEmpty(errorMessage))
            {
                result.errorMessage = errorMessage;
                result.isSuccessful = false;
            }
            return result;
        }

        private static SPResult<T, G> GetResult<T, G>(int returnValue, string errorMessage, List<T> dataT, G dataG)
        {
            var result = new SPResult<T, G>();
            result.dataT = dataT;
            result.dataG = dataG;

            if (returnValue == 0 || returnValue == 200 || returnValue == 201)
            {
                result.isSuccessful = true;
            }
            if (!string.IsNullOrEmpty(errorMessage))
            {
                result.errorMessage = errorMessage;
                result.isSuccessful = false;
            }
            return result;
        }

        public static async Task<SPResult<T>> GetJsonResultAsync<T>(IUnitOfWork unitOfWork, string query, object obj = null, bool isStoredProc = true)
        {
            return await _getJsonResultAsync<T>(unitOfWork, query, obj, isStoredProc);
        }
        public static async Task<SPResult<List<T>>> GetQueryAsync<T>(IUnitOfWork unitOfWork, string query, object obj = null, bool isStoredProc = true)
        {
            var parameters = new ExcutionParameters(obj);
            System.Data.CommandType? _commandType = null;
            if (isStoredProc)
                _commandType = CommandType.StoredProcedure;
            var reader = await unitOfWork.Connection.QueryAsync<T>(query, parameters, transaction: unitOfWork.Transaction, commandType: _commandType);
            var data = reader.ToList();
            return GetResult<List<T>>(parameters.GetRetVal(), unitOfWork.InfoMessageBuilder.ToString(), data);
        }

        public static async Task<SPResult<T, G>> GetQueryMultipleTwoParamAsync<T, G>(IUnitOfWork unitOfWork, string query, object obj = null, bool isStoredProc = true)
        {

            DynamicParameters param = DynamicParameterManager.Create(obj);
            System.Data.CommandType? _commandType = null;
            if (isStoredProc)
                _commandType = CommandType.StoredProcedure;

            var reader = await unitOfWork.Connection.QueryMultipleAsync(query, param, transaction: unitOfWork.Transaction, commandType: _commandType);

            var DataT = (await reader.ReadAsync<T>()).ToList();
            var DataG = (await reader.ReadAsync<G>()).FirstOrDefault();
            await reader.DisposeAsync();
            return GetResult<T, G>(param.Get<int>("@retVal"), unitOfWork.InfoMessageBuilder.ToString(), DataT, DataG);

        }

        public static async Task<SPResult<T>> GetQueryFirstOrDefaultAsync<T>(IUnitOfWork unitOfWork, string query, object obj = null, bool isStoredProc = true)
        {
            var parameters = new ExcutionParameters(obj);
            System.Data.CommandType? _commandType = null;
            if (isStoredProc)
                _commandType = CommandType.StoredProcedure;
            var data = await unitOfWork.Connection.QueryFirstOrDefaultAsync<T>(query, parameters, transaction: unitOfWork.Transaction, commandType: _commandType);
            return GetResult<T>(parameters.GetRetVal(), unitOfWork.InfoMessageBuilder.ToString(), data);
        }

        private static async Task<SPResult<T>> _getJsonResultAsync<T>(IUnitOfWork unitOfWork, string query, object obj = null, bool isStoredProc = true)
        {
            var parameters = new ExcutionParameters(obj);
            System.Data.CommandType? _commandType = null;
            if (isStoredProc)
                _commandType = CommandType.StoredProcedure;

            var reader = await unitOfWork.Connection.ExecuteReaderAsync(query, parameters, transaction: unitOfWork.Transaction, commandType: _commandType);
            var data = reader.ReadResult<T>();
            return GetResult<T>(parameters.GetRetVal(), unitOfWork.InfoMessageBuilder.ToString(), data);
        }

    }
}
