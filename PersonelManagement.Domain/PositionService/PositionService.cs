using GetWay.Core.Model;
using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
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
using PersonelManagement.Core.Model.Test;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Security.Cryptography.Xml;
using System.Transactions;
using static PersonelManagement.Core.Model.Position.PositionDapper;

namespace PersonelManagement.Domain
{
    public class PositionService : Service<Position, PositionInsertInputVM, BoolResult, PositionUpdateInputVM, BoolResult, object, BoolResult, object, PositionOuputDTO, PositionListFilterVM, PositionOuputDTO>, IPositionService
    {
        private readonly IPositionRepository _positionRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IPositionLogService _positionLogService;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserDetailRepository _userDetailRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PositionService(IPositionRepository PositionRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IPositionLogService positionLogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IOrganizationRepository organizationRepository, IUserOrganizationRepository userOrganizationRepository, IUserRepository userRepository, IUserDetailRepository userDetailRepository, IUnitOfWork unitOfWork) : base(PositionRepository, mapper)
        {
            _positionRepository = PositionRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _positionLogService = positionLogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _organizationRepository = organizationRepository;
            _userOrganizationRepository = userOrganizationRepository;
            _userRepository = userRepository;
            _userDetailRepository = userDetailRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetByParams(Position_DTO model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_List_Input_Model>();
            var result = await _positionRepository.GetByParam(mappingModel);

            if (result.data == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }
        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetParentsByParams(PositionParentUtil_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_ParentUtil_Input_Model>();
            var result = await _positionRepository.GetParentUtilByParam(mappingModel);

            if (result.data == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetByWithoutParentParams(PositionWithoutParent_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_WithoutParent_Input_Model>();
            var result = await _positionRepository.GetByWithoutParentParams(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };

        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetOrganizationDepartmentByParams(PositionDepartment_Dto model)
        {
            var mappingMode = model.Adapt<Subsidy_Organization_Department_Input_Model>();
            var result = await _positionRepository.GetOrganizationDepartmentByParams(mappingMode);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllUperByPositionIdParams(PositionAllUper_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_AllUper_Input_Model>();
            var result = await _positionRepository.GetAllUperByPositionIdParams(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerPositionsByParams(PositionAllLower_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_AllLower_Input_Model>();
            var result = await _positionRepository.GetAllLowerPositionsParams(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerPositionsInChartParams(PositionAllLowerInChart_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_AllLowerInChart_Input_Model>();
            var result = await _positionRepository.GetAllLowerPositionsInChartParams(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerByPositionIdParams(PositionAllLowerById_Dto model)
        {
            var mappingParam = model.Adapt<Subsidy_Position_AllLowerByPositionId_Input_Model>();
            var result = await _positionRepository.GetAllLowerPositionsByPositionIdParams(mappingParam);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> GetAllLowerInChartByPositionIdsParams(PositionAllLowerParam_Dto model, PositionAllLowerIds_Dto idsModel)
        {
            var mappingModelId = idsModel.Adapt<Subsidy_Position_InChartIds_Input_Model>();
            var mappingModel = model.Adapt<Subsidy_Position_InChart_Input_Model>();
            var result = await _positionRepository.GetAllLowerPositionsInChartByPositionIdsParams(mappingModel, mappingModelId);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage
            };
        }
        public async Task<ServiceResult<Subsidy_Position_List_Output_DTO>> SearchPositionsParentsUtil(PositionSearch_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_Position_Search_Input_Model>();
            var result = await _positionRepository.SearchPositionsParentsUtil(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_Position_List_Output_DTO>
            {
                data = new Subsidy_Position_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<Subsidy_Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage
            };
        }

        public async Task<BoolResult> CreateAsync(PositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            Position obj = dto.Adapt<Position>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.LastModifiedByUserId = _requestInfo.UserId;
            obj.LastModifiedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.JobName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.JobName);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _positionRepository.AddEntityAsync(obj, cancellationToken);
                await _positionLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _positionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _positionRepository.UpdateAsync(getData, cancellationToken);
                await _positionLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<long> PositioPeronnelCountAsync(long type, CancellationToken cancellationToken)
        {
            return await _positionRepository.PositioPeronnelCount(type, cancellationToken);
        }


        public async Task<PositionOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _positionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<PositionOuputDTO>();
                    res.Name = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language).data;
                    res.JobName = LanguageManager.FilterByLanguage(getData.JobName, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<PositionOuputDTO> UserOganizationDepartmentPersonnelAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _positionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, query => query.Include(o => o.UserPositions).ThenInclude(oi => oi.User));
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<PositionOuputDTO>();
                foreach (var item in getData.UserPositions)
                {
                    res.Personnel.Add(new UserInfo_On_PositionOuputDTO
                    {
                        DisplayName = item.User.DisplayName,
                        FirstName = LanguageManager.FilterByLanguage(item.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(item.User.LastName, _requestLanguage.Language).data,
                    });
                }
                return res;
            }
            else
                return null;
        }

        public async Task<BoolResult> UpdateAsync(long id, PositionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _positionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            //getData = dto.Adapt<Position>();
            //getData = _mapper.Map<Position>(dto);

            if (!string.IsNullOrWhiteSpace(dto.Name))
                getData.Name = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);

            if (!string.IsNullOrWhiteSpace(dto.JobName))
                getData.JobName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.JobName, getData.JobName);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _positionRepository.UpdateAsync(getData, cancellationToken);
                await _positionLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<List<Position>> GetDepartments(long positionId, CancellationToken cancellationToken)
        {
            var user = _userRepository.GetById(_requestInfo.UserId);
            if (user == null)
                return null;
            //var kcUser = UserDetailManager.Instance.SearchUserDetailsByUserId(UserInfo.UserID);
            //int OrgId = kcUser.DefaultOrganizationId;
            List<Position> allNodes = new List<Position>();
            //var org = OrganizationManager.Instance.GetOrganization(_requestInfo.OrganizationId);
            var org = _organizationRepository.GetById(_requestInfo.OrganizationId);
            //UserOrganization userOrganization = UserOrganizationManager.Instance.SearchUserOrganizationsByUserIdAndOrganizationId(UserInfo.UserID, OrgId);
            UserOrganization userOrganization = await _userOrganizationRepository.GetByUserAndOrganizationId(_requestInfo.OrganizationId, _requestInfo.UserId, cancellationToken);
            //if (UserInfo.IsSuperUser || userOrganization.State == ((int)RadakaBaseEnum.UserOrganizationState.Creator))
            //   allNodes = PositionManager.Instance.SearchDepartmentsByOrganizationId(OrgId).ToList();
            if (user != null && user.IsSuperUser)
                // allNodes = await _positionRepository.SearchDepartmentsByOrganizationId(_requestInfo.OrganizationId, cancellationToken);
                if (userOrganization != null && org != null)
                {
                    /*var userOrganizationDepartment = UserOrganizationDepartmentManager.Instance.SearchUserOrganizationDepartmentsByUserOrganizationIdAndPositionId(userOrganization.Id, -1);
                    if (userOrganizationDepartment != null && !org.IsHolding)
                        allNodes = PositionManager.Instance.SearchDepartmentsByOrganizationId(OrgId).ToList();
                    else
                    {
                        var userOrganizationDepartments = UserOrganizationDepartmentManager.Instance.SearchUserOrganizationDepartmentsByUserOrganizationId(userOrganization.Id);
                        var allAccess = userOrganizationDepartments.Any(x => x.PositionId == -1);
                        if (allAccess)
                        {
                            allNodes.AddRange(PositionManager.Instance.getAllLowerPositionsInChart(chartParam.PositionId).Where(o => o.Type == ((int)RadakaBaseEnum.NodeType.Department)));
                        }
                        else
                        {
                            foreach (var dat in userOrganizationDepartments)
                            {
                                if (org.IsHolding && chartParam != null && chartParam.PositionId > 0)
                                {
                                    var parent = PositionManager.Instance.SearchPositionsParentsUtil(dat.PositionId, ((int)RadakaBaseEnum.NodeType.Department), false);
                                    if (parent != null && parent.Any(x => x.Id == chartParam.PositionId))
                                    {
                                        allNodes.Add(PositionManager.Instance.GetPosition(dat.PositionId));

                                        var lowerPosition = PositionManager.Instance.getAllLowerPositionsInChart(dat.PositionId).Where(o => o.Type == ((int)RadakaBaseEnum.NodeType.Department));
                                        if (lowerPosition != null && lowerPosition.Count() > 0)
                                            allNodes.AddRange(lowerPosition);
                                    }
                                }
                                else
                                {
                                    allNodes.Add(PositionManager.Instance.GetPosition(dat.PositionId));
                                    allNodes.AddRange(PositionManager.Instance.getAllLowerPositionsInChart(dat.PositionId).Where(o => o.Type == ((int)RadakaBaseEnum.NodeType.Department)));
                                }
                            }
                        }
                    }
                    */
                }

            return null;
        }

        public async Task<List<SmallUserDto>> GetDisplayNameOrRoleName(string DisplayNameOrRoleName, int PageIndex, int PageSize, CancellationToken cancellationToken)
        {
            if (_requestInfo.UserId <= 0)
                return null;

            List<SmallUserDto> searchResult = new List<SmallUserDto>();

            var states = new int[] { (int)UserOrganizationState.Employee, (int)UserOrganizationState.UserEmployee };
            var users = await _userDetailRepository
                .SearchByOrganizationIdAndDisplayName(_requestInfo.OrganizationId, cancellationToken, DisplayNameOrRoleName, "", PageIndex, PageSize, states);

            searchResult = (List<SmallUserDto>)users.Results.OrderBy(x => x.CurentOrgRoleNames);

            return searchResult;
        }
    }
}

