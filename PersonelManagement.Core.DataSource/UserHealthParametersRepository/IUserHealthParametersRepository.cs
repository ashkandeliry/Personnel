using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
    public interface IUserHealthParametersRepository : IRepository<UserHealthParameter>
    {
        Task<List<UserHealthParameter>> List(UserHealthParametersFilter model, CancellationToken cancellationToken);
        Task<UserHealthParameter> GetByParamId(int ParamId, CancellationToken cancellationToken);
        Task<List<UserHealthParameter>> GetByHealthParamId(int healthParamId, CancellationToken cancellationToken);
        Task<SPResult<UserHealthParametersDetailList>> GetByParam(UserHealthParametersFilter model);
        Task<UserHealthParameter> GetParentNamebyHealthId(int healthId, CancellationToken cancellationToken);

    }
}

