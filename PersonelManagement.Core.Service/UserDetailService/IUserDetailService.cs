using GetWay.Share.Model.Personel.Core.Model.PersonnelFinal;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
namespace PersonelManagement.Core.Service
{
    public interface IUserDetailService : IElasticSearchService
    {
        public Task<BoolResult> CreateAsync(UserDetailInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserDetailOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<UserDetailOuputDTO> GetByUserIdAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserDetailInputVM dto, CancellationToken cancellationToken);
        public Task<ApiResult<UserDetailOuputDTO>> GetAllUserDetailRelationInChartAsync(UserDetail_GetByParam_Filter_DTO dto);
        public Task<ApiResult<UserDetailOuputDTO>> GetAllUserDetailAssistantsInChartAsync(UserDetail_GetByParam_Filter_DTO dto);
        public Task<ApiResult<UserDetailOuputDTO>> GetUserDetailBossesInChartAsync(UserDetail_BossesInChart_Filter_DTO dto);
        public Task<ApiResult<UserDetailOuputDTO>> GetAllLowerUserPositionsAsync(UserDetail_AllLowerUserPositions_Filter_DTO dto);
    }
}

