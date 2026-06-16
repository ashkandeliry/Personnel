using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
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

namespace PersonelManagement.Domain
{
    public class UserOrganizationService :  IUserOrganizationService
    {
        private readonly IUserOrganizationRepository _UserOrganizationRepository;
        private readonly IUserAccessLevelRepository _UserAccessLevelRepository;
        private readonly IUserJobRepository _UserJobRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IGenericElasticService<UserOrganizationElasticVm> _elasticSearch;
        private readonly IUserRepository _userRepository;
        public UserOrganizationService(IUserOrganizationRepository UserOrganizationRepository, IUserJobRepository UserJobRepository, IUserAccessLevelRepository UserAccessLevelRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestInfo requestInfo,
            IOrganizationRepository organizationRepository, IRequestLanguage requestLanguage, IGenericElasticService<UserOrganizationElasticVm> elasticSearch, IUserRepository userRepository)
        {
            _UserOrganizationRepository = UserOrganizationRepository;
            _UserAccessLevelRepository = UserAccessLevelRepository;
            _UserJobRepository = UserJobRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _organizationRepository = organizationRepository;
            _elasticSearch = elasticSearch;
            _userRepository = userRepository;
        }

        public async Task<BoolResult> CreateAsync(UserOrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserOrganization obj = dto.Adapt<UserOrganization>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            var result = await _UserOrganizationRepository.AddEntityAsync(obj, cancellationToken);
           // if (obj.OrganizationId.HasValue)
           // {
           //     var organization = await _organizationRepository
           //.GetByIdAsync(cancellationToken, obj.OrganizationId.Value);
           //     var employeeCount = await _organizationRepository.GetEmployeeCount(obj.OrganizationId.Value, cancellationToken);
           //     organization.EmployeeCount = employeeCount;
           //     await _organizationRepository.UpdateAsync(organization,cancellationToken);
           // }
            var elasticData = result.Adapt<UserOrganizationElasticVm>();
            await new UserOrganizationElasticsHelper(_elasticSearch, _UserOrganizationRepository, _organizationRepository, _userRepository)
                .ElasticIndexer(elasticData, _requestLanguage, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByIdAsync(cancellationToken, (int)id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            var hasDependency = await _UserAccessLevelRepository.GetByUserOrganization(id, cancellationToken);
            var userJobs = await _UserJobRepository.GetByUserOrganizationId(id, cancellationToken);
            if (hasDependency.Count > 0 || userJobs.Count > 0)
            {
                throw new Exception("35");
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _UserOrganizationRepository.UpdateAsync(getData, cancellationToken);

            await _elasticSearch.DeleteAsync(getData.Id.ToString());

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserOrganizationOuputDTO> GetByUserAndOrganizationId(long userId, int OrganizationId, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByUserAndOrganizationId(OrganizationId, userId, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOrganizationOuputDTO>();
                return res;
            }
            else
                return null;

        }
        public async Task<UserOrganizationOuputDTO> GetByUserOrganizationId( int userOrganizationId, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByUserOrganizationId(userOrganizationId, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOrganizationOuputDTO>();
                return res;
            }
            else
                return null;

        }
        public async Task<List<UserOrganizationOuputDTO>> ListByUserIdAsync(long userId, CancellationToken cancellationToken)
        {
            var model = new UserOrganizationListFilterVm()
            {
                userId = userId,
                pageIndex = 1,
                pageSize = int.MaxValue,
            };
            var userOrganization = await _UserOrganizationRepository.GetByParam(model);
            var result = userOrganization.data.result.Adapt<List<UserOrganizationOuputDTO>>();
            return result;

        }

        public async Task<List<UserOrganizationOuputDTO>> ListByOrganizationIdAndDisplaynameAsync(int OrganizationId, string? name, CancellationToken cancellationToken)
        {
            var model = new UserOrganizationListFilterVm()
            {
                OrganizationId = OrganizationId,
                CompanyName = name,
                pageIndex = 1,
                pageSize = int.MaxValue,
            };
            var userOrganization = await _UserOrganizationRepository.GetByParam(model);
            var result = userOrganization.data.result.Adapt<List<UserOrganizationOuputDTO>>();
            return result;
        }

        public async Task<UserOrganizationOuputDTO> GetById_OrganizationAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Organization);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOrganizationOuputDTO>();
                return res;
            }
            else
                return null;
        }

        public async Task<UserOrganizationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            //   var getData = await _UserOrganizationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Organization);
            var getData = await _UserOrganizationRepository.GetByOrganizationId((int)id, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOrganizationOuputDTO>();
                return res;
            }
            else
                return null;

        }
        
       
        
        public async Task<long?> GetByPersonnelCodeAsync(int code, int organizationId, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByPersonnelCodeAsync(code,organizationId, cancellationToken);
            if (getData == null)
                return null;
            return getData.UserId;
        }
        
        public async Task<ServiceResult<UserOrganizationListDTO>> GetByParams(UserOrganizationListFilterVm model)
        {

            var pageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
            var pageSize = model?.pageSize ?? _pagingSettings.PageSize;

            var elasticHelper =
                new UserOrganizationElasticsHelper(_elasticSearch, _UserOrganizationRepository, _organizationRepository, _userRepository);

            //var esRes = await elasticHelper.ElasticFilter(model,_requestLanguage, pageIndex, pageSize);

            //if (esRes.isSuccessful && esRes.Data?.Any() == true)
            //{
            //    return new ServiceResult<UserOrganizationListDTO>
            //    {
            //        isSuccessful = true,
            //        data = new UserOrganizationListDTO
            //        {
            //            result = esRes.Data.Adapt<List<UserOrganizationOutPutDTO>>(),
            //            totalCount = esRes.TotalCount
            //        }
            //    };
            //}

            var dbRes = await _UserOrganizationRepository.GetByParam(model);

            if (dbRes == null || !dbRes.isSuccessful)
            {
                return new ServiceResult<UserOrganizationListDTO>
                {
                    isSuccessful = false,
                    errorMessage = dbRes?.errorMessage
                };
            }

            ApplyLanguage(dbRes.data.result);
            return new ServiceResult<UserOrganizationListDTO>
            {
                isSuccessful = true,
                data = new UserOrganizationListDTO
                {
                    result = dbRes.data.result,
                    totalCount = dbRes.data.totalCount
                }
            };
        }


        public async Task<BoolResult> UpdateAsync(long id, UserOrganizationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByIdAsync(cancellationToken, (int)id);
            if (getData == null || getData.DeletedOnDate != null)
                return new BoolResult() { Data = false, Message = "4" };//data not found

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            await _UserOrganizationRepository.UpdateAsync(getData, cancellationToken);

            var elasticData = getData.Adapt<UserOrganizationElasticVm>();

            await new UserOrganizationElasticsHelper(_elasticSearch, _UserOrganizationRepository, _organizationRepository, _userRepository)
                .ElasticIndexer(elasticData, _requestLanguage, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
            => await new UserOrganizationElasticsHelper(_elasticSearch, _UserOrganizationRepository, _organizationRepository, _userRepository).Reindex(cancellationToken);

        public async Task<BoolResult> IndexRemove()
            => await new UserOrganizationElasticsHelper(_elasticSearch, _UserOrganizationRepository, _organizationRepository, _userRepository)
            .IndexRemove();

        public Task<BoolResult> DeleteAllIndicesAsync()
        {
            throw new NotImplementedException();
        }

        private void ApplyLanguage(IEnumerable<dynamic> items)
        {
            foreach (var item in items)
            {
                item.CompanyName = LanguageManager
                    .FilterByLanguage(item.CompanyName, _requestLanguage.Language)
                    .data;
                
            }
        }

    }
}

