using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class DocumentTypeService : Service<DocumentType, DocumentTypeInsertInputVM, BoolResult, DocumentTypeUpdateInputVM, BoolResult, object, BoolResult, object, DocumentTypeOuputDTO, DocumentTypeListFilterVM, DocumentTypeOuputDTO>, IDocumentTypeService
    {
        private readonly IDocumentRepository _DocumentRepository;
        private readonly IDocumentTypeRepository _DocumentTypeRepository;
        private readonly IRequestInfo _requestInfo;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestLanguage _requestLanguage;

        public DocumentTypeService(IDocumentTypeRepository DocumentTypeRepository, IDocumentRepository DocumentRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(DocumentTypeRepository, mapper)
        {
            _DocumentRepository = DocumentRepository;
            _DocumentTypeRepository = DocumentTypeRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(DocumentTypeInsertInputVM dto, CancellationToken cancellationToken)
        {
            DocumentType obj = new DocumentType
            {
                Code = dto.Code,
                CreatedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                IsDelete = false,
                RecordStatus = (byte)RecordStatus.On,
                LastModifiedByUserId = _requestInfo.UserId,
                LastModifiedOnDate = DateTime.Now,
                Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title)
            };

            var result = await _DocumentTypeRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _DocumentTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            var hasDependency = await _DocumentRepository.GetByDocumentTypeId(id, cancellationToken);
            if (hasDependency.Count > 0 )
            {
                throw new Exception("35"); 
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            await _DocumentTypeRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<DocumentTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _DocumentTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    //var res = _mapper.Map<DocumentTypeOuputDTO>(getData);
                    var res = getData.Adapt<DocumentTypeOuputDTO>();

                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }
        public async Task<DocumentTypeOuputDTO?> GetByCodeAsync(int code, CancellationToken cancellationToken)
        {
            var getData = await _DocumentTypeRepository.GetByCodeAsync(code, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<DocumentTypeOuputDTO>();

                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    return res;
                }
            }
            return null;
        }

        public async Task<PagedResult<DocumentTypeOuputDTO>> ListAsync(DocumentTypeListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            var getData = await _DocumentTypeRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<DocumentTypeOuputDTO> PagedData = new PagedResult<DocumentTypeOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<DocumentTypeOuputDTO>();
                    //var data = _mapper.Map<DocumentTypeOuputDTO>(item);
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, DocumentTypeUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _DocumentTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            getData.Code = dto.Code;
            await _DocumentTypeRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
    }
}

