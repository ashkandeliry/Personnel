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
    public class TokenRepository : Repository<Token>, ITokenRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        public TokenRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SPResult<Token_List_Model>> GetByParams(Token_List_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<TokenVM, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetTokenByParams]", model);
            return new SPResult<Token_List_Model>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Token_List_Model()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }

    }
}

