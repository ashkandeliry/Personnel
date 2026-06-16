using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;

namespace PersonelManagement.Core.DataSource
{
	public interface IUserJobRepository : IRepository<UserJob>
	{
        Task<SPResult<UserJobOuputDTOList>> GetByParam(UserJobListFilterVM model);
        Task<List<UserJob>> GetByUserOrganizationId(long userOrganizationId,CancellationToken cancellationToken);
    }
}

