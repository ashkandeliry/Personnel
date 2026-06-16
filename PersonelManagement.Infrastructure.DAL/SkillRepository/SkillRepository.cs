
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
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

        public async Task<SPResult<SkillOutPutDtoList>> GetByParams(SkilListFilterVm model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<SkillVM, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetSkillsByParams]", model);
            return new SPResult<SkillOutPutDtoList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new SkillOutPutDtoList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }


    }
}

