using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class SkillService : Service<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>,
        ISkillService
    {
        private readonly IUserSkillRepository _userSkillRepository;
        private readonly ISkillRepository _service;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IDocumentService _documentService;

        public SkillService(ISkillRepository service, IUserSkillRepository userSkillRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IDocumentService documentService) : base(service, mapper)
        {
            _userSkillRepository = userSkillRepository;
            _service = service;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _documentService = documentService;
        }

        public async Task<BoolResult> CreateAsync(CreateSkillRequestDto dto, CancellationToken cancellationToken)
        {
            Skill obj = dto.Adapt<Skill>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);


            var result = await _service.AddEntityAsync(obj, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _service.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            var hasDependency = await _userSkillRepository.GetBySkillId(id, cancellationToken);
            if (hasDependency.Count > 0)
            {
                throw new Exception("35");
                
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _service.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<SkillDTO> GetAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _service.GetByIdAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    AttachmentVM logo = new AttachmentVM();
                    if (getData.FileId != null)
                    {
                        logo = await _documentService.GetFileAsync(getData.FileId.Value, cancellationToken);
                    }

                    var res = getData.Adapt<SkillDTO>();
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    res.logo = logo;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }
        public async Task<ServiceResult<SkillOutPutDtoList>> RootListByType(SkilListFilterVm dto)
        {
            return await GetByParams(dto);
        }
        public async Task<ServiceResult<SkillOutPutDtoList>> ListByParentIdAndType(SkilListFilterVm dto)
        {
            return await GetByParams(dto);
        }

        public async Task<ServiceResult<SkillOutPutDtoList>> GetByParams(SkilListFilterVm model)
        {
            var mappingModel = model.Adapt<SkilListFilterVm>();
            var result = await _service.GetByParams(mappingModel);
            if (result == null)
                return new ServiceResult<SkillOutPutDtoList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                AttachmentVM Attachment = new AttachmentVM();
                if (item.FileId != null)
                    Attachment = await _documentService.GetFileAsync(item.FileId.Value, CancellationToken.None);
                item.logo = Attachment;

            }
            return new ServiceResult<SkillOutPutDtoList>()
            {
                data = new SkillOutPutDtoList()
                {
                    result = result.data.result,

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
        public async Task<BoolResult> UpdateAsync(int id, UpdateSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var getData = await _service.GetByIdAsync(cancellationToken, (int)id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;


            await _service.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

 