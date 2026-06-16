
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using Personel.Core.Model;

namespace PersonelManagement.Core.Service
{
    public interface IUserContractService 
    {
        public Task<PagedResult<UsersContractOuputDTO>> ListAsync(UsersContractListFilterVM dto, CancellationToken cancellationToken);
    }
}

