using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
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
using System.Threading;

namespace PersonelManagement.Domain
{
    public class OrganizationLocationService : Service<OrganizationLocation, OrganizationLocationInsertInputVM, BoolResult, OrganizationLocationUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationLocationOuputDTO, OrganizationLocationListFilterVM, OrganizationLocationOuputDTO>, IOrganizationLocationService
    {
        private readonly IOrganizationLocationRepository _OrganizationLocationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IDocumentService _documentService;
        private readonly IOrganizationService _OrganizationService;



        public OrganizationLocationService(IOrganizationLocationRepository OrganizationLocationRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestInfo requestInfo,
            IRequestLanguage requestLanguage, IDocumentService documentService, IOrganizationService organizationService) : base(OrganizationLocationRepository, mapper)
        {
            _OrganizationLocationRepository = OrganizationLocationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _documentService = documentService;
            _OrganizationService=organizationService;
        }


        public async Task<BoolResult> CreateAsync(OrganizationLocationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var obj = dto.Adapt<OrganizationLocation>();
            //OrganizationLocation obj = _mapper.Map<OrganizationLocation>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
            obj.ManagerName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.ManagerName);

            var result = await _OrganizationLocationRepository.AddEntityAsync(obj, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationLocationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _OrganizationLocationRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<OrganizationLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Organization);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    AttachmentVM Attachment = new AttachmentVM();
                    if (getData.AttachmentId != null)
                        Attachment = await _documentService.GetFileAsync(getData.AttachmentId.Value, cancellationToken);
                    var res = getData.Adapt<OrganizationLocationOuputDTO>();
                    //var res = _mapper.Map<OrganizationLocationOuputDTO>(getData);
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    res.ManagerName = LanguageManager.FilterByLanguage(getData.ManagerName, _requestLanguage.Language).data;
                    res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
                    res.Attachments = Attachment;
                    res.Organization.Name = LanguageManager.FilterByLanguage(getData.Organization.Name, _requestLanguage.Language).data;
                    res.Organization.Description = LanguageManager.FilterByLanguage(getData.Organization.Description, _requestLanguage.Language).data;
                    //res.Organization = _mapper.Map<OrganizationOuputDTO_On_OrganizationLocationOuputDTO>(getData.Organization);
                    //res.Organization = getData.Organization.Adapt<OrganizationOuputDTO_On_OrganizationLocationOuputDTO>();
                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<PagedResult<OrganizationLocationOuputDTO>> ListAsync(OrganizationLocationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _OrganizationLocationRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<OrganizationLocationOuputDTO> PagedData = new PagedResult<OrganizationLocationOuputDTO>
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
                    var data = item.Adapt<OrganizationLocationOuputDTO>();
                    AttachmentVM Attachment = new AttachmentVM();
                    if (data.AttachmentId != null)
                        Attachment = await _documentService.GetFileAsync(data.AttachmentId.Value, cancellationToken);
                    data.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    //data.Organization = item.Organization.Adapt<OrganizationOuputDTO_On_OrganizationLocationOuputDTO>();
                    data.ManagerName = LanguageManager.FilterByLanguage(item.ManagerName, _requestLanguage.Language).data;
                    data.Organization.Name = LanguageManager.FilterByLanguage(item.Organization.Name, _requestLanguage.Language).data;
                    data.Organization.Description = LanguageManager.FilterByLanguage(item.Organization.Description, _requestLanguage.Language).data;
                    data.Attachments = Attachment;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, OrganizationLocationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationLocationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<OrganizationLocation>();
            //var data = item.Adapt<OrganizationLocationOuputDTO>();

            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);

            if (!string.IsNullOrWhiteSpace(dto.ManagerName))
                getData.ManagerName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.ManagerName, getData.ManagerName);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            await _OrganizationLocationRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<ServiceResult<OrganizationLocationOuputDTOList>> GetByParams(OrganizationLocationListFilterVM model)
        {
            var mappingModel = model.Adapt<OrganizationLocationListFilterVM>();
            var result = await _OrganizationLocationRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<OrganizationLocationOuputDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                item.ManagerName= LanguageManager.FilterByLanguage(item.ManagerName, _requestLanguage.Language).data;
                item.Title= LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                item.Address= LanguageManager.FilterByLanguage(item.Address, _requestLanguage.Language).data;
                AttachmentVM Attachment = new AttachmentVM();
                if (item.AttachmentId != null)
                    Attachment = await _documentService.GetFileAsync(item.AttachmentId.Value, CancellationToken.None);
                item.Attachments = Attachment;
                var organizationDto = await _OrganizationService.GetAsync(
                 item.OrganizationId,
                 CancellationToken.None
             );
                item.Organization= organizationDto.Adapt<OrganizationDetailsForLocationDto>();
            }
            return new ServiceResult<OrganizationLocationOuputDTOList>()
            {
                data = new OrganizationLocationOuputDTOList()
                {
                    result = result.data.result.Adapt<List<OrganizationLocationOuputDTO>>(),

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
    }
}

