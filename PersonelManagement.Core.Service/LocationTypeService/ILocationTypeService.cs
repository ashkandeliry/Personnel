using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
    public interface ILocationTypeService : IService<LocationType, LocationTypeInsertInputVM, BoolResult, LocationTypeUpdateInputVM, BoolResult, object, BoolResult, object, LocationTypeOuputDTO, LocationTypeListFilterVM, LocationTypeOuputDTO>
    {
        public Task<BoolResult> CreateAsync(LocationTypeInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<LocationTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<LocationTypeOuputDTO>> ListAsync(LocationTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, LocationTypeUpdateInputVM dto, CancellationToken cancellationToken);

    }
}

