using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Microsoft.Extensions.Options;
using HRBoxLibrary.Helper.Extensions;
using Service.Domain;
using MapsterMapper;
using PersonelManagement.Core.Service;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using HRBoxLibrary.Helper.Enum;
using System.Transactions;
using GetWay.Share.Model;
using HRBoxLibrary.Helper;
using MultiLanguage.Helper;
using Mapster;
namespace PersonelManagement.Domain
{
    public class DocumentService : Service<Document, DocumentInsertInputVM, BoolResult, DocumentUpdateInputVM, BoolResult, object, BoolResult, object, DocumentOuputDTO, DocumentListFilterVM, DocumentOuputDTO>, IDocumentService
    {
        private readonly IDocumentRepository _DocumentRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IDocumentLogService _documentLogService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IDocumentTypeRepository _documentTypeRepository;
        private readonly IRequestLanguage _requestLanguage;

        public DocumentService(IDocumentRepository DocumentRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IDocumentLogService documentLogService,
            IDocumentTypeService documentTypeService, IRequestLanguage requestLanguage, IDocumentTypeRepository documentTypeRepository) : base(DocumentRepository, mapper)
        {
            _DocumentRepository = DocumentRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _documentLogService = documentLogService;
            _documentTypeService = documentTypeService;
            _requestLanguage = requestLanguage;
            _documentTypeRepository = documentTypeRepository;
        }


        public async Task<BoolResult> CreateAsync(DocumentInsertInputVM dto, CancellationToken cancellationToken)
        {
            await CheckDocumentType(dto.DocumentTypeId, cancellationToken);

            Document obj = new Document
            {
                IsDelete = false,
                CreatedByUserId = _requestInfo.UserId,
                LastModifiedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                LastModifiedOnDate = DateTime.Now,
                RecordStatus = (byte)GetWay.Share.Model.Enums.RecordStatus.On,
                DocumentTypeId = dto.DocumentTypeId,
                FileId = dto.FileId,
                UserId = dto.UserId,
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _DocumentRepository.AddEntityAsync(obj, cancellationToken);
                await _documentLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> CreateByCodeAsync(DocumentInsertInputByCodeVM dto, CancellationToken cancellationToken)
        {
            long DocumentTypeId = -1;
            var getData = await _documentTypeService.GetByCodeAsync(dto.DocumentTypeCode, cancellationToken);
            if (getData == null)
            {
                var doctype = new DocumentType()
                {
                    Code = dto.DocumentTypeCode,
                    Title = dto.Title,

                };
                var res = await _documentTypeRepository.AddEntityAsync(doctype, cancellationToken);
                DocumentTypeId = res.Id;
            }
            else
            {
                DocumentTypeId = getData.Id;
            }
            Document obj = new Document
            {
                IsDelete = false,
                CreatedByUserId = dto.UserId,
                CreatedOnDate = DateTime.Now,
                RecordStatus = (byte)GetWay.Share.Model.Enums.RecordStatus.On,
                DocumentTypeId = DocumentTypeId,
                FileId = dto.FileId,
                UserId = dto.UserId,
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _DocumentRepository.AddEntityAsync(obj, cancellationToken);
                await _documentLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _DocumentRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _DocumentRepository.UpdateAsync(getData, cancellationToken);
                await _documentLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<DocumentOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {

            var getData = await _DocumentRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.DocumentType, X => X.User);

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<DocumentOuputDTO>();
                result.Type = new DocumentType_On_DocumentOuputDTO
                {
                    Code = getData.DocumentType.Code,
                    Title = LanguageManager.FilterByLanguage(getData.DocumentType.Title, _requestLanguage.Language).data,
                    Id = getData.DocumentType.Id
                };
                return result;
            }
            else
                return null;

        }
        public async Task<DocumentCodeOuputDTO?> GetByUsreIdAndCodeAsync(long usreId, int code, CancellationToken cancellationToken)
        {
            var getData = await _documentTypeService.GetByCodeAsync(code, cancellationToken);
            if (getData == null)
            {
                return null;
            }
            var data = await _DocumentRepository.GetByUserIdAndDocumentTypeId(usreId, getData.Id, cancellationToken);
            if (data != null)
            {
                return data.Adapt<DocumentCodeOuputDTO>();
            }
            return null;

        }

        public async Task<PagedResult<DocumentOuputDTO>> ListAsync(DocumentListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _DocumentRepository.List(dto.UserId, PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<DocumentOuputDTO> PagedData = new PagedResult<DocumentOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<DocumentOuputDTO>();
                data.Type = new DocumentType_On_DocumentOuputDTO
                {
                    Code = item.DocumentType.Code,
                    Title = LanguageManager.FilterByLanguage(item.DocumentType.Title, _requestLanguage.Language).data,
                    Id = item.DocumentType.Id
                };
                PagedData.Results.Add(data);
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, DocumentUpdateInputVM dto, CancellationToken cancellationToken)
        {
            await CheckDocumentType(dto.DocumentTypeId, cancellationToken);
            var getData = await _DocumentRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.FileId = dto.FileId;
            getData.DocumentTypeId = dto.DocumentTypeId;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _DocumentRepository.UpdateAsync(getData, cancellationToken);
                await _documentLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        private async Task CheckDocumentType(long id, CancellationToken cancellationToken)
        {
            var getData = await _documentTypeService.GetAsync(id, cancellationToken);
            if (getData == null)
                throw new Exception("نوع مستند انتخاب شده معتبر نمیباشد");
        }

    }
}

