using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
	public interface IPositionRepository : IRepository<Position>
	{
        Task<SPResult<Position_List_Model>> GetByParam(Position_List_Input_Model model);
        Task<SPResult<Position_List_Model>> GetParentUtilByParam(Position_ParentUtil_Input_Model model);
        Task<SPResult<Position_List_Model>> GetPositionsWithoutValidParent(Position_WithoutParent_Input_Model model);
        Task<SPResult<Position_List_Model>> GetOrganizationDepartmentByParams (Organization_Department_Input_Model model);
        Task<SPResult<Position_List_Model>> GetAllUperByPositionIdParams (Position_AllUper_Input_Model model);
        Task<SPResult<Position_List_Model>> GetPositionAndDescendants(Position_AllLower_Input_Model model);
        Task<SPResult<Position_List_Model>> GetPositionDescendantsByParentId(Position_AllLowerInChart_Input_Model model);
        Task<SPResult<Position_List_Model>> GetDescendantsByPositionId(Position_AllLowerByPositionId_Input_Model model);
        Task<SPResult<Position_List_Model>> GetDescendantsByPositionIds(Position_InChart_Input_Model model, Position_InChartIds_Input_Model idsModel);
        Task<SPResult<Position_List_Model>> SearchPositionsParentsUtil (Position_Search_Input_Model model);
        Task<List<Position>> GetByIds(List<int> ids , CancellationToken cancellationToken);
		Task<long> PositioPeronnelCount(long Type, CancellationToken cancellationToken);
        Task<SPResult<Position_List_Model>> GetAllLowerPositionsByPositionIdParams(Position_AllLowerByPositionId_Input_Model model);
        Task<List<Position>> GetByOrganizationId (int OrganizationId, CancellationToken cancellationToken);

        Task<List<Position>> GetPositionsByOrganizationAndType(int organizationId, PersonnelBySectionSplitor type, CancellationToken cancellationToken);

    }
}

