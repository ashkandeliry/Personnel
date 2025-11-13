using BaseInfo.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface IRoleService : IService<Role, RoleInsertInputVM, BoolResult, RoleUpdateInputVM, BoolResult, object, BoolResult, object, RoleOuputDTO, RoleListFilterVM, RoleOuputDTO>
    {
        public Task<BoolResult> CreateAsync(RoleInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, RoleUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<RoleOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        //public Task<PagedResult<RoleOuputDTO>> ListAsync(RoleListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        //public Task<List<RoleRoutOutputDto>> GetRouteListAsynce( CancellationToken cancellationToken);
    }
}

