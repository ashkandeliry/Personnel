using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using GetWay.Share.Model.GeneralModels.CommonModels;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Domain
{
    public class UserPositionService : Service<UserPosition, UserPositionInsertInputVM, BoolResult, UserPositionUpdateInputVM, BoolResult, object, BoolResult, object, UserPositionOuputDTO, UserPositionListFilterVM, UserPositionOuputDTO>, IUserPositionService
    {
        private readonly IUserPositionRepository _userPositionRepository;
        private readonly IUserRepository _userRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IUserService _userService;
        private readonly IPositionService _positionService;
        private readonly IPositionRepository _positionRepository;
        private readonly IGenericElasticService<UserPositionElastics> _elasticSearch;
        public UserPositionService(IUserPositionRepository UserPositionRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper,
            IRequestInfo requestInfo, IUserService userService,
            IPositionService positionService, IRequestLanguage requestLanguage, IGenericElasticService<UserPositionElastics> elasticSearch, IUserRepository userRepository, IPositionRepository positionRepository) : base(UserPositionRepository, mapper)
        {
            _userPositionRepository = UserPositionRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userService = userService;
            _positionService = positionService;
            _requestLanguage = requestLanguage;
            _elasticSearch = elasticSearch;
            _userRepository = userRepository;
            _positionRepository = positionRepository;
        }


        public async Task<BoolResult> CreateAsync(UserPositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var userInfo = await _userService.GetAsync(dto.UserId, cancellationToken);
            if (userInfo == null)
                throw new Exception("174");//کاربر مورد نظر معتبر نمیباشد

            var positionInfo = await _positionService.GetAsync(dto.PositionId, cancellationToken);
            if (positionInfo == null)
                throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد

            UserPosition obj = dto.Adapt<UserPosition>();
            //UserPosition obj = _mapper.Map<UserPosition>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;

            obj.LastModifiedByUserId = _requestInfo.UserId;
            obj.LastModifiedOnDate = DateTime.Now;

            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;

            var result = await _userPositionRepository.AddEntityAsync(obj, cancellationToken);
            var elasicData = result.Adapt<UserPositionElastics>();
            await new UserPositionElasticsHelper(_elasticSearch, _userPositionRepository, _positionRepository).ElasticIndexer(elasicData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };

        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userPositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _userPositionRepository.UpdateAsync(getData, cancellationToken);

            await _elasticSearch.DeleteAsync(getData.Id.ToString());


            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<UserPositionOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userPositionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, q => q.Include(o => o.User).Include(o => o.Position));
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<UserPositionOuputDTO>();
                    res.User = new Position_User_Info_DTO
                    {
                        FirstName = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(getData.User.LastName, _requestLanguage.Language).data,
                        UserId = getData.User.UserId,
                    };
                    res.Id = getData.Position.Id;
                    res.Name = LanguageManager.FilterByLanguage(getData.Position.Name, _requestLanguage.Language).data;
                    res.JobName = LanguageManager.FilterByLanguage(getData.Position.JobName, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }
        public async Task<BoolResult> UpdateAsync(long id, UserPositionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var userInfo = await _userService.GetAsync(dto.UserId, cancellationToken);
            if (userInfo == null)
                throw new Exception("174");//کاربر مورد نظر معتبر نمیباشد

            var positionInfo = await _positionService.GetAsync(dto.PositionId, cancellationToken);
            if (positionInfo == null)
                throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد

            var getData = await _userPositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            dto.Adapt(getData);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;


            await _userPositionRepository.UpdateAsync(getData, cancellationToken);
            var elasicData = getData.Adapt<UserPositionElastics>();
            await new UserPositionElasticsHelper(_elasticSearch, _userPositionRepository, _positionRepository).ElasticIndexer(elasicData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<ServiceResult<UserPosition_List_Output_DTO>> GetByParams(UserPosition_DTO model)
        {
            var pageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
            var pageSize = model?.pageSize ?? _pagingSettings.PageSize;

            var elasticHelper =
            new UserPositionElasticsHelper(_elasticSearch, _userPositionRepository, _positionRepository);

            var esRes = await elasticHelper.ElasticFilter(model, pageIndex, pageSize);
            if (esRes != null)
            {
                if (esRes.isSuccessful && esRes.Data?.Any() == true)
                {
                    ApplyLanguage(esRes.Data);
                    return new ServiceResult<UserPosition_List_Output_DTO>
                    {
                        isSuccessful = true,
                        data = new UserPosition_List_Output_DTO
                        {
                            result = esRes.Data.Adapt<List<UserPosition_Get_DTO>>(),
                            totalCount = esRes.TotalCount
                        }
                    };
                }
            }

            var mappingModel = model.Adapt<UserPosition_List_Input_Model>();
            mappingModel.userId = _requestInfo.UserId;
            var result = await _userPositionRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<UserPosition_List_Output_DTO>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            ApplyLanguage(result.data.result);

            return new ServiceResult<UserPosition_List_Output_DTO>()
            {
                data = new UserPosition_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<UserPosition_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }

        public async Task<ServiceResult<Position_Get_FirstBoss_Model>> GetFirstBossinChart(PositionFirstBossDto model)
        {
            var mappingModel = model.Adapt<Position_FirstBoss_Input_Model>();
            var result = await _userPositionRepository.GetFirstBossinChart(mappingModel);

            if (result == null)
                return new ServiceResult<Position_Get_FirstBoss_Model> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_Get_FirstBoss_Model>
            {
                data = new Position_Get_FirstBoss_Model()
                {
                    UserId = result.data.UserId,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage
            };
        }

        public async Task<PagedResult<UserPositionListDTO>> UserOganizationDepartmentAsync(PaginationVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            var getData = new PagedResult<UserPositionListDTO>();

            var model = new UserPosition_List_Input_Model()
            {
                pageIndex = PageIndex,
                pageSize = PageSize,
            };

            var data = await _userPositionRepository.GetByParam(model);

            getData.Results = data.data.result.Select(x => new UserPositionListDTO()
            {
                Id = x.Id,
                Name = x.Name,
                PersonnelCount = 0
            }).ToList();

            if (getData.Results.Count <= 0)
                return null;

            PagedResult<UserPositionListDTO> PagedData = new PagedResult<UserPositionListDTO>
            {
                CurrentPage = PageIndex,
                PageCount = (int)Math.Ceiling((double)data.data.result.Count() / PageSize),
                PageSize = PageSize,
                RowCount = getData.RowCount,
                TotalCount = data.data.result.Count()
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    //TODO مقدار department بجای 1 
                    long personnelCount = await _positionService.PositioPeronnelCountAsync(1, cancellationToken);
                    PagedData.Results.Add(new UserPositionListDTO
                    {
                        Id = item.Id,
                        Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data,
                        PersonnelCount = personnelCount
                    }
                    );
                }
            }
            return PagedData;
        }
        public async Task<List<UserPositionDto>> GetPersonInPosition(long positionId, CancellationToken cancellationToken)
        {
            List<UserPositionDto> data = new List<UserPositionDto>();

            UserPosition_List_Input_Model model = new UserPosition_List_Input_Model()
            {
                positionId = positionId,

            };
            var userPositions = await _userPositionRepository.GetByParam(model);
            foreach (var item in userPositions.data.result)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var newUser = new UserPositionDto()
                    {
                        Id = (int)item.Id,
                        PositionId = (int)item.PositionId,
                        PositionName = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data,
                        UserId = (int)item.UserId,
                    };
                    data.Add(newUser);
                }
            }
            return data;
        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
            => await new UserPositionElasticsHelper(_elasticSearch, _userPositionRepository, _positionRepository).Reindex(cancellationToken);

        public async Task<BoolResult> IndexRemove()
            => await new UserPositionElasticsHelper(_elasticSearch, _userPositionRepository, _positionRepository).IndexRemove();

        public Task<BoolResult> DeleteAllIndicesAsync()
        {
            throw new NotImplementedException();
        }

        private void ApplyLanguage(IEnumerable<dynamic> items)
        {
            foreach (var item in items)
            {
                item.Name = LanguageManager
                    .FilterByLanguage(item.Name, _requestLanguage.Language)
                    .data;
            }
        }

    }
}

