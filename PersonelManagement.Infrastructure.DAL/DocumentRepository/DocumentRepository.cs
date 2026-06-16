using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;


namespace PersonelManagement.Infrastructure.DAL
{
    public class DocumentRepository : Repository<Document>, IDocumentRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public DocumentRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;

        }
        public async Task<Document?> GetByUserIdAndDocumentTypeId(long userId, int DocumentTypeId, CancellationToken cancellationToken)
        {
            return await Table.Where(o => o.UserId == userId && o.DocumentTypeId == DocumentTypeId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<SPResult<DocumentOuputDTOList>> GetByParam(DocumentListFilterVM model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<DocumentOuputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetUserDocumentByParams]", model);
            return new SPResult<DocumentOuputDTOList>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new DocumentOuputDTOList()
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
        public async Task<List<Document>> GetByDocumentTypeId(long documentTypeId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.DocumentTypeId == documentTypeId && w.DeletedOnDate == null).ToListAsync(cancellationToken);
        }
    }
}

