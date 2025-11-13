using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Transactions;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace PersonelManagement.Domain
{
    public class UserPositionService : Service<UserPosition, UserPositionInsertInputVM, BoolResult, UserPositionUpdateInputVM, BoolResult, object, BoolResult, object, UserPositionOuputDTO, UserPositionListFilterVM, UserPositionOuputDTO>, IUserPositionService
    {
        private readonly IUserPositionRepository _userPositionRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IUserPositionLogService _userPositionLogService;
        private readonly IUserService _userService;
        private readonly IPositionService _positionService;

        public UserPositionService(IUserPositionRepository UserPositionRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper,
            IRequestInfo requestInfo, IUserPositionLogService userPositionLogService, IUserService userService,
            IPositionService positionService, IRequestLanguage requestLanguage) : base(UserPositionRepository, mapper)
        {
            _userPositionRepository = UserPositionRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userPositionLogService = userPositionLogService;
            _userService = userService;
            _positionService = positionService;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> CreateAsync(UserPositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var userInfo = await _userService.GetAsync(dto.UserId, cancellationToken);
            if (userInfo == null)
                throw new Exception("کاربر مورد نظر معتبر نمیباشد");

            var positionInfo = await _positionService.GetAsync(dto.PositionId, cancellationToken);
            if (positionInfo == null)
                throw new Exception("پوزیشن مورد نظر معتبر نمیباشد");

            UserPosition obj = dto.Adapt<UserPosition>();
            //UserPosition obj = _mapper.Map<UserPosition>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;

            obj.LastModifiedByUserId = _requestInfo.UserId;
            obj.LastModifiedOnDate = DateTime.Now;

            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _userPositionRepository.AddEntityAsync(obj, cancellationToken);
                await _userPositionLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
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

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _userPositionRepository.UpdateAsync(getData, cancellationToken);
                await _userPositionLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<UserPositionOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userPositionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { 1 }, query => query.Include(o => o.User).Include(o => o.Position));
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<UserPositionOuputDTO>();
                    //var res = _mapper.Map<UserPositionOuputDTO>(getData);
                    res.User = new User_On_UserPositionOuputDTO
                    {
                        FirstName = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language).data,
                        UserId = getData.User.UserId,
                    };
                    res.Position = new Position_On_UserPositionOuputDTO
                    {
                        Id = getData.Position.Id,
                        Name = LanguageManager.FilterByLanguage(getData.Position.Name, _requestLanguage.Language).data,
                        JobName = LanguageManager.FilterByLanguage(getData.Position.JobName, _requestLanguage.Language).data,
                    };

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
                throw new Exception("کاربر مورد نظر معتبر نمیباشد");

            var positionInfo = await _positionService.GetAsync(dto.PositionId, cancellationToken);
            if (positionInfo == null)
                throw new Exception("پوزیشن مورد نظر معتبر نمیباشد");

            var getData = await _userPositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            //getData = dto.Adapt<UserPosition>();
            dto.Adapt(getData);

            //getData = _mapper.Map<UserPosition>(dto);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _userPositionRepository.UpdateAsync(getData, cancellationToken);
                await _userPositionLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<ServiceResult<Subsidy_UserPosition_List_Output_DTO>> GetByParams(UserPosition_DTO model)
        {
            var mappingModel = model.Adapt<Subsidy_UserPosition_List_Input_Model>();
            var result = await _userPositionRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<Subsidy_UserPosition_List_Output_DTO>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_UserPosition_List_Output_DTO>()
            {
                data = new Subsidy_UserPosition_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<Subsidy_UserPosition_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }

        public async Task<ServiceResult<Subsidy_Position_Get_FirstBoss_Model>> GetFirstBossinChart(PositionFirstBoss_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_FirstBoss_Input_Model>();
            var result = await _userPositionRepository.GetFirstBossinChart(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_Position_Get_FirstBoss_Model> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_Get_FirstBoss_Model>
            {
                data = new Subsidy_Position_Get_FirstBoss_Model()
                {
                    UserId = result.data.UserId,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage
            };
        }


        public async Task<PagedResult<UserPositionListDTO>> UserOganizationDepartmentAsync(int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;
            var getData = new PagedResult<UserPositionListDTO>();

            var model = new Subsidy_UserPosition_List_Input_Model()
            {
                pageIndex = pageIndex,
                pageSize = pageSize,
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

            Subsidy_UserPosition_List_Input_Model model = new Subsidy_UserPosition_List_Input_Model()
            {
                positionId = positionId,
                pageSize = int.MaxValue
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
    }
}

