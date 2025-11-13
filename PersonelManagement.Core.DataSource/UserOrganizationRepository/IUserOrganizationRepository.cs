using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserOrganization.UserOrganizationDapper;
namespace PersonelManagement.Core.DataSource
{
    public interface IUserOrganizationRepository : IRepository<UserOrganization>
    {
        Task<SPResult<Subsidy_UserOrganization_List_Model>> GetByParam(Subsidy_UserOrganization_List_Input_Model model);
        Task<UserOrganization?> GetByUserAndOrganizationId(long OrganizationId, long UserId, CancellationToken cancellationToken);
    }
}

