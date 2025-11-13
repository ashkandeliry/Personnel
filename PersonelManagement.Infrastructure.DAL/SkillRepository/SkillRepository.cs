using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.CommonModels;
using PersonelManagement.Core.Model.Models.SkillModels;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class SkillRepository : Repository<Skill>, ISkillRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public SkillRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SPResult<Skill_List_Model>> GetByParams(Skill_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<SkillVM, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetSkillsByParams]", model);
            return new SPResult<Skill_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Skill_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }
    }
}

