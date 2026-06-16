using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class PositionService : Service<Position, PositionInsertInputVM, BoolResult, PositionUpdateInputVM, BoolResult, object, BoolResult, object, PositionOuputDTO, PositionListFilterVM, PositionOuputDTO>, IPositionService
    {
        private readonly IPositionRepository _positionRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserPositionRepository _userPositionRepository;
        private readonly IUserDetailRepository _userDetailRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PositionService(IPositionRepository PositionRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IOrganizationRepository organizationRepository, IUserOrganizationRepository userOrganizationRepository, IUserRepository userRepository, IUserDetailRepository userDetailRepository, IUnitOfWork unitOfWork, IUserPositionRepository userPositionRepository) : base(PositionRepository, mapper)
        {
            _positionRepository = PositionRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _organizationRepository = organizationRepository;
            _userOrganizationRepository = userOrganizationRepository;
            _userRepository = userRepository;
            _userDetailRepository = userDetailRepository;
            _unitOfWork = unitOfWork;
            _userPositionRepository = userPositionRepository;
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetByParams(PositionGetByParam_DTO model)
        {
            var mappingModel = model.Adapt<Position_List_Input_Model>();
            var result = await _positionRepository.GetByParam(mappingModel);

            if (result.data == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };

        }
        public async Task<ServiceResult<Position_List_Output_DTO>> GetParentsByParams(PositionParentUtil_Dto model)
        {
            var mappingModel = model.Adapt<Position_ParentUtil_Input_Model>();
            var result = await _positionRepository.GetParentUtilByParam(mappingModel);

            if (result.data == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetPositionsWithoutValidParent(PositionWithoutParent_Dto model)
        {
            var mappingModel = model.Adapt<Position_WithoutParent_Input_Model>();
            var result = await _positionRepository.GetPositionsWithoutValidParent(mappingModel);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };

        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetOrganizationDepartmentByParams(PositionDepartment_Dto model)
        {
            var mappingMode = model.Adapt<Organization_Department_Input_Model>();
            var result = await _positionRepository.GetOrganizationDepartmentByParams(mappingMode);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetAllUperByPositionIdParams(PositionAllUper_Dto model)
        {
            var mappingModel = model.Adapt<Position_AllUper_Input_Model>();
            var result = await _positionRepository.GetAllUperByPositionIdParams(mappingModel);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetPositionAndDescendants(PositionAllLower_Dto model)
        {
            var mappingModel = model.Adapt<Position_AllLower_Input_Model>();
            var result = await _positionRepository.GetPositionAndDescendants(mappingModel);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetPositionDescendantsByParentId(PositionAllLowerInChart_Dto model)
        {
            var mappingModel = model.Adapt<Position_AllLowerInChart_Input_Model>();
            var result = await _positionRepository.GetPositionDescendantsByParentId(mappingModel);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetDescendantsByPositionId(PositionAllLowerById_Dto model)
        {
            var mappingParam = model.Adapt<Position_AllLowerByPositionId_Input_Model>();
            var result = await _positionRepository.GetDescendantsByPositionId(mappingParam);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                errorMessage = result.errorMessage,
                isSuccessful = result.isSuccessful
            };
        }

        public async Task<ServiceResult<Position_List_Output_DTO>> GetDescendantsByPositionIds(PositionAllLowerParamDto model, PositionAllLowerIdsDto idsModel)
        {
            var mappingModelId = idsModel.Adapt<Position_InChartIds_Input_Model>();
            var mappingModel = model.Adapt<Position_InChart_Input_Model>();
            var result = await _positionRepository.GetDescendantsByPositionIds(mappingModel, mappingModelId);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage
            };
        }
        public async Task<ServiceResult<Position_List_Output_DTO>> SearchPositionsParentsUtil(PositionSearchDto model)
        {
            var mappingModel = model.Adapt<Position_Search_Input_Model>();
            var result = await _positionRepository.SearchPositionsParentsUtil(mappingModel);

            if (result == null)
                return new ServiceResult<Position_List_Output_DTO> { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Position_List_Output_DTO>
            {
                data = new Position_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<Position_Get_DTO>>(),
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
            await _positionRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _positionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _positionRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<long> PositioPeronnelCountAsync(long type, CancellationToken cancellationToken)
        {
            return await _positionRepository.PositioPeronnelCount(type, cancellationToken);
        }


        public async Task<PositionOuputDTO> GetAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _positionRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<PositionOuputDTO>();
                    res.Personnel = new List<UserInfo_On_PositionOuputDTO>();
                    res.Name = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language).data;
                    res.JobName = LanguageManager.FilterByLanguage(getData.JobName, _requestLanguage.Language).data;

                    var userPotions = await _userPositionRepository.GetByPositionIdAsync(getData.Id, cancellationToken);
                    if (userPotions.Count > 0)
                    {
                        var personnel = await _userRepository.GetByListUserId(userPotions.Select(s => s.UserId).ToList(), cancellationToken);
                        foreach (var item in personnel)
                        {
                            UserInfo_On_PositionOuputDTO prs = new UserInfo_On_PositionOuputDTO();
                            prs.FirstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                            prs.LastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data;
                            res.Personnel.Add(prs);
                        }
                    }

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<BoolResult> UpdateAsync(int id, PositionUpdateInputVM dto, CancellationToken cancellationToken)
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

            await _positionRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<List<UsersListDto>> GetPersonnelBySection(PersonnelBySectionSplitor type, CancellationToken cancellationToken)
        {
            var positions = await _positionRepository.GetPositionsByOrganizationAndType(_requestInfo.OrganizationId, type, cancellationToken);
            if (positions == null || !positions.Any())
                return null;
            var positionIds = positions.Select(w => w.Id).ToList();

            var userPositions = await _userPositionRepository.GetByPositionIds(positionIds, cancellationToken);
            if (userPositions == null)
                return null;
            if (userPositions.Count == 0)
                return null;
            var userIds = userPositions.Select(w => w.UserId).ToList();

            var users = await _userRepository.GetByListUserId(userIds, cancellationToken);

            return users.Select(u =>
            {
                var userPosition = userPositions.FirstOrDefault(up => up.UserId == u.UserId);
                var position = positions.FirstOrDefault(p => p.Id == userPosition?.PositionId);

                return new UsersListDto
                {
                    UserId = u.UserId,
                    DisplayName = LanguageManager.FilterByLanguage(u.FirstName, _requestLanguage.Language).data + " " + LanguageManager.FilterByLanguage(u.LastName, _requestLanguage.Language).data,
                    JobName = LanguageManager.FilterByLanguage(position.JobName, _requestLanguage.Language).data,
                };
            }).ToList();

        }


        public async Task<List<Position>> GetDepartments(int positionId, CancellationToken cancellationToken)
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
            var users = await _userRepository.SearchUsers(new Filter_User_Model { orgId = _requestInfo.OrganizationId, displayOrRoleName = DisplayNameOrRoleName, pageIndex = PageIndex, pageSize = PageSize });

            //mr Deliry
            // searchResult = (List<SmallUserDto>)users.data.result.OrderBy(x => x.CurentOrgRoleNames);
            searchResult = null;
            return searchResult;
        }

        public async Task<Position_List_Output_DTO> GetByIds(PositionGetByIds_Dto model, CancellationToken cancellationToken)
        {
            Position_List_Output_DTO positionList = new Position_List_Output_DTO();
            positionList.result = new List<Position_Get_DTO>();
            List<int> positionIds = new List<int>();
            foreach (var item in model.positionIds)
            {
                int positionId = (int)item;
                positionIds.Add(positionId);
            }
            var getData = await _positionRepository.GetByIds(positionIds, cancellationToken);
            foreach (var item in getData)
            {
                if (item != null && item.DeletedOnDate == null)
                {
                    var fiterData = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language);
                    if (fiterData != null)
                    {
                        var res = item.Adapt<Position_Get_DTO>();
                        res.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                        res.JobName = LanguageManager.FilterByLanguage(item.JobName, _requestLanguage.Language).data;
                        positionList.result.Add(res);
                    }
                }
            }
            return positionList;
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
                        FirstName = LanguageManager.FilterByLanguage(item.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(item.User.LastName, _requestLanguage.Language).data,
                    });
                }
                return res;
            }
            else
                return null;
        }
    }
}

