using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;
namespace PersonelManagement.Core.Service
{
    public interface IUserPositionService : IService<UserPosition, UserPositionInsertInputVM, BoolResult, UserPositionUpdateInputVM, BoolResult, object, BoolResult, object, UserPositionOuputDTO, UserPositionListFilterVM, UserPositionOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UserPositionInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserPositionUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);

        public Task<ServiceResult<Subsidy_UserPosition_List_Output_DTO>> GetByParams(UserPosition_DTO model);
        public Task<ServiceResult<Subsidy_Position_Get_FirstBoss_Model>> GetFirstBossinChart(PositionFirstBoss_Dto model);
        public Task<UserPositionOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<UserPositionListDTO>> UserOganizationDepartmentAsync(int? pageSize, int? pageIndex, CancellationToken cancellationToken);//ToDo
        public Task<List<UserPositionDto>> GetPersonInPosition(long positionId,CancellationToken cancellationToken);//ToDo
    }
}

