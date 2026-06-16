using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface IUserPositionService : IService<UserPosition, UserPositionInsertInputVM, BoolResult, UserPositionUpdateInputVM, BoolResult, object, BoolResult, object, UserPositionOuputDTO, UserPositionListFilterVM, UserPositionOuputDTO>, IElasticSearchService
    {
        public Task<BoolResult> CreateAsync(UserPositionInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserPositionUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<ServiceResult<UserPosition_List_Output_DTO>> GetByParams(UserPosition_DTO model);
        public Task<ServiceResult<Position_Get_FirstBoss_Model>> GetFirstBossinChart(PositionFirstBossDto model);
        public Task<UserPositionOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<UserPositionListDTO>> UserOganizationDepartmentAsync(PaginationVM dto, CancellationToken cancellationToken);//ToDo
        public Task<List<UserPositionDto>> GetPersonInPosition(long positionId,CancellationToken cancellationToken);//ToDo
    }
}

