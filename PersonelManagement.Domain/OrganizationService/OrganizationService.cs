using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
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
    public class OrganizationService : Service<Organization, OrganizationInsertInputVM, BoolResult, OrganizationUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationOuputDTO, OrganizationListFilterVM, OrganizationOuputDTO>, IOrganizationService
    {
        private readonly IUserOrganizationRepository _UserOrganizationRepository;
        private readonly IOrganizationLocationRepository _OrganizationLocationRepository;
        private readonly IPositionRepository _positionRepository;
        private readonly IOrganizationRepository _OrganizationRepository;
        private readonly IHealthParametersRepository _healthParametersRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IRequestInfo _requestInfo;
        private readonly IMapper _mapper;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IGenericElasticService<OrganizationElasticVm> _elasticSearch;
        private readonly IDocumentService _DocumentService;


        public OrganizationService(IOrganizationRepository OrganizationRepository, IHealthParametersRepository healthParametersRepository, IUserOrganizationRepository UserOrganizationRepository, IPositionRepository PositionRepository, IOrganizationLocationRepository OrganizationLocationRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IDocumentService documentService, IGenericElasticService<OrganizationElasticVm> elasticSearch) : base(OrganizationRepository, mapper)
        {
            _UserOrganizationRepository = UserOrganizationRepository;
            _OrganizationLocationRepository = OrganizationLocationRepository;
            _positionRepository = PositionRepository;
            _OrganizationRepository = OrganizationRepository;
            _healthParametersRepository = healthParametersRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _elasticSearch = elasticSearch;
            _DocumentService = documentService;
        }


        /// <summary> TODO
        /// فیلد زی نباید در این جدول باشد : DefaultOrgPlaceId
        /// فیلد زیر چرا کلید خارجی روی جدول پکیج ندار ؟ PackageId
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<BoolResult> CreateAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            Organization obj = dto.Adapt<Organization>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.LastModifiedOnDate = DateTime.Now;
            obj.LastModifiedByUserId = _requestInfo.UserId;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
            obj.BusinessField = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BusinessField);

            var result = await _OrganizationRepository.AddEntityAsync(obj, cancellationToken);
            var elasticData = result.Adapt<OrganizationElasticVm>();

            await new OrganizationElasticsHelper(_elasticSearch, _OrganizationRepository).ElasticIndexer(elasticData, _requestLanguage, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }



        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            var organizationLocations = await _OrganizationLocationRepository.GetByOrganizationId(id, cancellationToken);
            var positions = await _positionRepository.GetByOrganizationId(id, cancellationToken);
            var userOrganizations = await _UserOrganizationRepository.GetByOrganizationIdListAsync(id, cancellationToken);
            var healthParameters = await _healthParametersRepository.GetByOrganizationId(id, cancellationToken);

            if (organizationLocations.Any() || positions.Any() || userOrganizations.Any() || healthParameters.Any())
            {
                throw new Exception("35");
            }

            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;
            await _OrganizationRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<OrganizationOuputDTO> GetAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationRepository.GetByIdAsync(cancellationToken, (int)id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                AttachmentVM attachmentData = new AttachmentVM();
                if (getData.FileId != null)
                {
                    attachmentData = await _DocumentService.GetFileAsync(getData.FileId.Value, cancellationToken);
                }
                if (fiterData != null)
                {
                    var res = getData.Adapt<OrganizationOuputDTO>();
                    res.EmployeeCount = await _OrganizationRepository.GetEmployeeCount((int)id, cancellationToken);
                    res.Name = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language).data;
                    res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
                    res.BusinessField = LanguageManager.FilterByLanguage(getData.BusinessField, _requestLanguage.Language).data;
                    res.Attachment = attachmentData;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }


        public async Task<BoolResult> UpdateAsync(int id, OrganizationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;



            if (!string.IsNullOrWhiteSpace(dto.Name))
                getData.Name = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);
            // getData.BusinessField = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.BusinessField, getData.BusinessField);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;


            await _OrganizationRepository.UpdateAsync(getData, cancellationToken);

            var elasticData = getData.Adapt<OrganizationElasticVm>();
            await new OrganizationElasticsHelper(_elasticSearch, _OrganizationRepository).ElasticIndexer(elasticData, _requestLanguage, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        private void ApplyLanguage(IEnumerable<dynamic> items)
        {
            foreach (var item in items)
            {
                item.Name = LanguageManager
                    .FilterByLanguage(item.Name, _requestLanguage.Language)
                    .data;

                item.Description = LanguageManager
                    .FilterByLanguage(item.Description, _requestLanguage.Language)
                    .data;

                item.BusinessField = LanguageManager
                    .FilterByLanguage(item.BusinessField, _requestLanguage.Language)
                    .data;

            }
        }

        public async Task<ServiceResult<OrganizationOuputDTOList>> GetByParams(OrganizationListFilterVM model)
        {
            var mappingModel = model.Adapt<OrganizationListFilterVM>();

            var pageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
            var pageSize = model?.pageSize ?? _pagingSettings.PageSize;

            var elasticHelper = new OrganizationElasticsHelper(_elasticSearch, _OrganizationRepository);

            //var esRes = await elasticHelper.ElasticFilter(model, _requestLanguage, pageIndex, pageSize);
            //foreach (var item in esRes.Data)
            //{
            //    item.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
            //    item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
            //    item.BusinessField = LanguageManager.FilterByLanguage(item.BusinessField, _requestLanguage.Language).data;
            //    AttachmentVM attachmentData = new AttachmentVM();
            //    if (item.FileId != null)
            //    {
            //        attachmentData = await _DocumentService.GetFileAsync(item.FileId.Value, CancellationToken.None);
            //    }
            //    item.Attachment = attachmentData;

            //}
            //if (esRes.isSuccessful && esRes.Data?.Any() == true)
            //{
            //    return new ServiceResult<OrganizationOuputDTOList>
            //    {
            //        isSuccessful = true,
            //        data = new OrganizationOuputDTOList
            //        {
            //            result = esRes.Data.Adapt<List<OrganizationOuputDTO>>(),
            //            totalCount = esRes.TotalCount
            //        }
            //    };
            //}


            var result = await _OrganizationRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<OrganizationOuputDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                
                AttachmentVM attachmentData = new AttachmentVM();
                if (item.FileId != null)
                {
                    attachmentData = await _DocumentService.GetFileAsync(item.FileId.Value, CancellationToken.None);
                }
                item.Attachment = attachmentData;

            }

            ApplyLanguage(result.data.result);

            return new ServiceResult<OrganizationOuputDTOList>()
            {
                data = new OrganizationOuputDTOList()
                {
                    result = result.data.result.Adapt<List<OrganizationOuputDTO>>(),

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }

        public async Task<LongResult> CreateEntityIdResponseAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            Organization obj = dto.Adapt<Organization>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);

            var result = await _OrganizationRepository.AddEntityAsync(obj, cancellationToken);

            return new LongResult { Data = result.Id, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> IndexRemove()
            => await new OrganizationElasticsHelper(_elasticSearch, _OrganizationRepository)
            .IndexRemove();

        public async Task IncrementEmployeeCountAsync(int organizationId, CancellationToken cancellationToken)
        {
            await _OrganizationRepository
                .IncrementEmployeeCountAsync(organizationId, cancellationToken);
        }

    }
}

