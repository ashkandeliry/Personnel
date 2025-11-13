using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.CommonModels;
using Service.Infrastructure.DAL.Repositories;
using System.Data.Entity.Core.Objects.DataClasses;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserOrganization.UserOrganizationDapper;

namespace PersonelManagement.Infrastructure.DAL
{
    public class UserOrganizationRepository : Repository<UserOrganization>, IUserOrganizationRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserOrganizationRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SPResult<Subsidy_UserOrganization_List_Model>> GetByParam(Subsidy_UserOrganization_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<Subsidy_UserOrganization_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserOrganizationByParams]", model);

            return new SPResult<Subsidy_UserOrganization_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserOrganization_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }


        public async Task<UserOrganization?> GetByUserAndOrganizationId(long OrganizationId, long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId && w.OrganizationId == OrganizationId).FirstOrDefaultAsync();
        }
    }
}

