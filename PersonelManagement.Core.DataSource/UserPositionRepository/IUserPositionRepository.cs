using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
    public interface IUserPositionRepository : IRepository<UserPosition>
    {
        Task<SPResult<UserPosition_List_Model>> GetByParam(UserPosition_List_Input_Model model);
        Task<SPResult<UserPosition_List_Model>> GetUpperUserIdsInChart(UserPosition_InChart model);
        Task<SPResult<UserPosition_Id_Model>> GetUpperUserIdsInChart(UserPosition_Id_InChart model);
        Task<SPResult<UserPosition_List_Model>> SearchAllLowerUserPositions(UserPosition_Id_InChart model);
        Task<SPResult<Position_Get_FirstBoss_Model>> GetFirstBossinChart(Position_FirstBoss_Input_Model model);
        Task<List<UserPosition>> GetByUserIdAndOrganizationIdAsync(long UserId, int organizationId, CancellationToken cancellationToken);
        Task<List<UserPosition>> GetByUserIdAsync(long UserId, CancellationToken cancellationToken);
        Task<List<UserPosition>> GetByPositionIdAsync(int positionId, CancellationToken cancellationToken);
        Task<List<UserPosition>> GetAllForElasticsAsync(CancellationToken cancellationToken);
        Task<List<UserPosition>> GetByPositionIds(List<int> positionIds, CancellationToken cancellationToken);
        Task<List<UserPosition>> GetByPositionIdAsync(int positionId, bool isDeleted, CancellationToken cancellationToken);

    }
}

