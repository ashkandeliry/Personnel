using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
    public interface IHealthParametersRepository : IRepository<HealthParameter>
    {
        Task<List<HealthParameter>> GetByids(List<int> ids, CancellationToken cancellationToken);
        Task<SPResult<HeathParametersOutPutVMList>> GetByParam(HeathParametersFilterVM model);

        Task<List<HealthParameter>> GetByOrganizationId(int organizationId,CancellationToken cancellationToken);
        Task<HealthParameter> GetByParentId(int parentId,CancellationToken cancellationToken);
    }
}

