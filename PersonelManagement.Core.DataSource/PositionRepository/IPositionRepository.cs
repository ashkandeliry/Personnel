using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Test;
using Service.Core.DataSource;
using static PersonelManagement.Core.Model.Position.PositionDapper;
namespace PersonelManagement.Core.DataSource
{
	public interface IPositionRepository : IRepository<Position>
	{
        Task<SPResult<Subsidy_Position_List_Model>> GetByParam(Subsidy_Position_List_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetParentUtilByParam(Subsidy_Position_ParentUtil_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetByWithoutParentParams (Subsidy_Position_WithoutParent_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetOrganizationDepartmentByParams (Subsidy_Organization_Department_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetAllUperByPositionIdParams (Subsidy_Position_AllUper_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsParams (Subsidy_Position_AllLower_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsInChartParams (Subsidy_Position_AllLowerInChart_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsByPositionIdParams (Subsidy_Position_AllLowerByPositionId_Input_Model model);
        Task<SPResult<Subsidy_Position_List_Model>> GetAllLowerPositionsInChartByPositionIdsParams (Subsidy_Position_InChart_Input_Model model, Subsidy_Position_InChartIds_Input_Model idsModel);
        Task<SPResult<Subsidy_Position_List_Model>> SearchPositionsParentsUtil (Subsidy_Position_Search_Input_Model model);
		Task<long> PositioPeronnelCount(long Type, CancellationToken cancellationToken);
    }
}

