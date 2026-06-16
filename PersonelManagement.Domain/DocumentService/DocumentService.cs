using GetWay.Share.Model.FileManager;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.ApiTools;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Transactions;
using static Personel.Core.Model.Enums;

namespace PersonelManagement.Domain
{
    public class DocumentService : Service<Document, DocumentInsertInputVM, BoolResult, DocumentUpdateInputVM, BoolResult, object, BoolResult, object, DocumentOuputDTO, DocumentListFilterVM, DocumentOuputDTO>, IDocumentService
    {
        private readonly IDocumentRepository _DocumentRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IDocumentTypeRepository _documentTypeRepository;
        private readonly IRequestLanguage _requestLanguage;
        private readonly GetWayServiceSettings _getWayServiceSettings;
        private readonly IUserRepository _UserRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public DocumentService(IDocumentRepository DocumentRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IDocumentTypeService documentTypeService, IRequestLanguage requestLanguage,
            IDocumentTypeRepository documentTypeRepository, IUserRepository userRepository,
            IHttpContextAccessor httpContextAccessor, IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings) : base(DocumentRepository, mapper)
        {
            _DocumentRepository = DocumentRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _documentTypeService = documentTypeService;
            _requestLanguage = requestLanguage;
            _documentTypeRepository = documentTypeRepository;
            _UserRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
            _getWayServiceSettings = getWayServiceSettings.Value;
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
                RecordStatus = (byte)RecordStatus.On,
                DocumentTypeId = dto.DocumentTypeId,
                FileId = dto.FileId,
                UserId = dto.UserId,
                //UploadStatus = dto.UploadStatus,
            };

            var result = await _DocumentRepository.AddEntityAsync(obj, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> CreateByCodeAsync(DocumentInsertInputByCodeVM dto, CancellationToken cancellationToken)
        {
            long DocumentTypeId = -1;
            var getData = await _documentTypeService.GetByCodeAsync(dto.DocumentTypeCode, cancellationToken);
            if (getData == null)
            {
                DocumentType doctype = new DocumentType
                {
                    Code = dto.DocumentTypeCode,
                    CreatedByUserId = _requestInfo.UserId,
                    CreatedOnDate = DateTime.Now,
                    IsDelete = false,
                    RecordStatus = (byte)RecordStatus.On,
                    Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title)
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
                RecordStatus = (byte)RecordStatus.On,
                DocumentTypeId = DocumentTypeId,
                FileId = dto.FileId,
                UserId = dto.UserId,
            };
            var data = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { dto.UserId }, x => x.UserDetails);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _DocumentRepository.AddEntityAsync(obj, cancellationToken);
                var user = await _UserRepository.GetByUserId(dto.UserId, cancellationToken);
                if (data?.UserDetails?.Any() == true)
                {
                    data.UserDetails.First().FileId = dto.FileId;
                    await _UserRepository.UpdateAsync(data, cancellationToken);
                }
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

            await _DocumentRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<DocumentOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {

            var getData = await _DocumentRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.DocumentType, X => X.User);

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<DocumentOuputDTO>();
                result.Type = new DocumentTypeInfoDto
                {
                    Code = getData.DocumentType.Code,
                    Title = LanguageManager.FilterByLanguage(getData.DocumentType.Title, _requestLanguage.Language).data,
                    Id = getData.DocumentType.Id
                };
                AttachmentVM Attachment = new AttachmentVM();
                if (getData.FileId != null)
                    Attachment = await GetFileAsync(getData.FileId, cancellationToken);
                result.User = new UserInfoDto
                {
                    UserId = getData.User.UserId,
                    FirstName = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language).data,
                    LastName = LanguageManager.FilterByLanguage(getData.User.LastName, _requestLanguage.Language).data,
                };
                result.Attachment = new AttachmentVM();
                result.Attachment = Attachment;
                result.FirstName = LanguageManager.FilterByLanguage(getData.User?.FirstName, _requestLanguage.Language).data ?? "";
                result.LastName = LanguageManager.FilterByLanguage(getData.User?.LastName, _requestLanguage.Language).data ?? "";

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
            //getData.UploadStatus = dto.UploadStatus;
            await _DocumentRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        private async Task CheckDocumentType(long id, CancellationToken cancellationToken)
        {
            var getData = await _documentTypeService.GetAsync(id, cancellationToken);
            if (getData == null)
                throw new Exception("183");//نوع مستند انتخاب شده معتبر نمیباشد
        }
        public async Task<AttachmentVM> GetFileAsync(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var cleanHeaders = new HeaderDictionary();

                if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Authorization", out var token))
                {
                    cleanHeaders.Add("Authorization", token);
                }

                var res = await RestService.Get<StringResults>(_getWayServiceSettings.AppUrl, $"api/v1/Attachment/{id}", cleanHeaders);

                return new AttachmentVM { url = res.Data };
            }
            catch (Exception ex)
            {
                return new AttachmentVM { url = "" };
            }
        }
        public async Task<UserFiles> GetUserImage(long UserId, Guid id, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(UserId, cancellationToken);
            if (user == null)
            {
                throw new Exception("167");//user not found
            }
            var files = new UserFiles() { UserId = user.UserId };
            var contentValue = new GetListAttachmentVM();

            var Profile = await GetByUsreIdAndCodeAsync(_requestInfo.UserId, ((int)UserDocumentType.Profile), cancellationToken);
            if (Profile != null)
            {
                contentValue.Ids.Add(Profile.FileId);
            }
            var Signature = await GetByUsreIdAndCodeAsync(_requestInfo.UserId, ((int)UserDocumentType.Signature), cancellationToken);
            if (Signature != null)
            {
                contentValue.Ids.Add(Signature.FileId);
            }
            var cleanHeaders = new HeaderDictionary();

            if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Authorization", out var token))
            {
                cleanHeaders.Add("Authorization", token);
            }

            var res = await RestService.Get<StringResults>(
                _getWayServiceSettings.AppUrl,
                $"api/v1/Attachment/Get/id:{id}",
                cleanHeaders
            );
            //files.ProfileUrl = res.Data(o => o.Id == Profile?.FileId).FirstOrDefault()?.Fullurl;

            return files;
        }
        public async Task<ServiceResult<DocumentOuputDTOList>> GetByParams(DocumentListFilterVM model)
        {
            var mappingModel = model.Adapt<DocumentListFilterVM>();
            mappingModel.UserId = _requestInfo.UserId;
            var result = await _DocumentRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<DocumentOuputDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.FirstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                item.LastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data;
                AttachmentVM Attachment = new AttachmentVM();
                if (item.FileId != null)
                    Attachment = await GetFileAsync(item.FileId, CancellationToken.None);
                item.Attachment = Attachment;
            }
            return new ServiceResult<DocumentOuputDTOList>()
            {
                data = new DocumentOuputDTOList()
                {
                    result = result.data.result,
                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
    }
}

