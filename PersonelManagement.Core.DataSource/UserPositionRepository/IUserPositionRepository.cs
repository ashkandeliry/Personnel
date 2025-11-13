using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
using System.Linq.Expressions;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;
namespace PersonelManagement.Core.DataSource
{
    public interface IUserPositionRepository : IRepository<UserPosition>
    {
        Task<SPResult<Subsidy_UserPosition_List_Model>> GetByParam(Subsidy_UserPosition_List_Input_Model model);
        Task<SPResult<Subsidy_UserPosition_List_Model>> GetUpperUserIdsInChart(Subsidy_UserPosition_InChart model);
        Task<SPResult<Subsidy_UserPosition_Id_Model>> GetUpperUserIdsInChart(Subsidy_UserPosition_Id_InChart model);
        Task<SPResult<Subsidy_UserPosition_List_Model>> SearchAllLowerUserPositions(Subsidy_UserPosition_Id_InChart model);
        Task<SPResult<Subsidy_Position_Get_FirstBoss_Model>> GetFirstBossinChart(Subsidy_Position_FirstBoss_Input_Model model);
        Task<List<UserPosition>> GetByUserIdAndOrganizationIdAsync(long UserId, int organizationId, CancellationToken cancellationToken, params Expression<Func<UserPosition, object>>[] includes);

    }
}

