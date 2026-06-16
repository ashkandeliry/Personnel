using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel;
using GetWay.Share.Model.Personel.Core.Model;
using GetWay.Share.Model.Personel.Core.Model.PageVM;
using HRBoxLibrary.Helper;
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
using Service.Core.DataSource;
using Service.Domain;
using System.Transactions;

namespace PersonelManagement.Domain
{
    public class AssetPermissionService : IAssetPermissionService
    {
        private readonly IRequestInfo _requestInfo;
        private readonly IAssetPermissionRepository _assetPermissionRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IPositionService _positionService;
        private readonly IUserPermissionService _userPermissionService;
        private readonly IAssetPermissionTypeRepository _assetPermissionTypeRepository;
        private readonly IPageService _pageService;
        private readonly IPositionRepository _positionRepository;
        private readonly IUserOrganizationService _userOrganizationService;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IOrganizationService _organizationService;
        private readonly IUserPositionService _userPositionService;


        public AssetPermissionService(IRepository<AssetPermission> repository, IMapper mapper, IRequestInfo requestInfo, IAssetPermissionRepository assetPermissionRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IPositionService positionService, IOrganizationService organizationService, IUserPermissionService userPermissionService, IAssetPermissionTypeRepository assetPermissionTypeRepository, IPageService pageService, IPositionRepository positionRepository, IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage, IUserPositionService userPositionService) //: base(repository, mapper)
        {
            _requestInfo = requestInfo;
            _assetPermissionRepository = assetPermissionRepository;
            _pagingSettings = pagingSettings.Value;
            _positionService = positionService;
            _userPermissionService = userPermissionService;
            _assetPermissionTypeRepository = assetPermissionTypeRepository;
            _pageService = pageService;
            _positionRepository = positionRepository;
            _userOrganizationService = userOrganizationService;
            _requestLanguage = requestLanguage;
            _organizationService = organizationService;
            _userPositionService = userPositionService;
        }

        public async Task<BoolResult> CreateAsync(AssetPermissionInsertInputVM dto, CancellationToken cancellationToken)
        {
            AssetPermission obj = dto.Adapt<AssetPermission>();

            var userPermissionInfo = await _userPermissionService.GetAsync(dto.UserPermissionId, cancellationToken);
            if (userPermissionInfo == null)
                throw new Exception("184");//userPermission یافت نشد

            if (dto.AssetType == ((int)AssetPermissionEnum.Page))
            {
                var pageInfo = await _pageService.GetAsync(dto.AssetId, cancellationToken);
                if (pageInfo == null)
                    throw new Exception("185");//page یافت نشد
                obj.AssetType = ((int)AssetPermissionEnum.Page);
            }
            else if (((int)dto.AssetType) == ((int)AssetPermissionEnum.Position))
            {
                var positionInfo = await _positionService.GetAsync((int)dto.AssetId, cancellationToken);
                if (positionInfo == null)
                    throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد
                obj.AssetType = ((int)AssetPermissionEnum.Position);
            }
            else if (dto.AssetType == ((int)AssetPermissionEnum.Form))
            {
                //if exist
                obj.AssetType = ((int)AssetPermissionEnum.Form);
            }
            else if (dto.AssetType == ((int)AssetPermissionEnum.Letter))
            {
                //if exist
                obj.AssetType = ((int)AssetPermissionEnum.Letter);
            }
            else if (dto.AssetType == ((int)AssetPermissionEnum.Report))
            {
                //if exist
                obj.AssetType = ((int)AssetPermissionEnum.Report);
            }
            else if (dto.AssetType == ((int)AssetPermissionEnum.Employee))
            {
                var positionInfo = await _positionService.GetAsync((int)dto.AssetId, cancellationToken);
                if (positionInfo == null)
                    throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد
                obj.AssetType = ((int)AssetPermissionEnum.Employee);
            }

            obj.AssetId = dto.AssetId;
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;

            await _assetPermissionRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _assetPermissionRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<AssetPermissionOutputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<AssetPermissionOutputDTO>();
                var names = await _assetPermissionTypeRepository.GetAssetName(result.AssetType, (int)result.AssetId, cancellationToken);
                var userPermissions = await _userPermissionService.GetAsync(getData.UserPermissionId, cancellationToken);

                result.AssetName = names[0];
                result.AssetTypeName = names[1];
                result.UserPermission = userPermissions;
                return result;
            }
            else
                return null;
        }

        public async Task<PagedResult<AssetPermissionOutputDTO>> ListAsync(AssetPermissionListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _assetPermissionRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<AssetPermissionOutputDTO> PagedData = new PagedResult<AssetPermissionOutputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<AssetPermissionOutputDTO>();

                var names = await _assetPermissionTypeRepository.GetAssetName(item.AssetType, (int)item.AssetId, cancellationToken);
                var userPermissions = await _userPermissionService.GetAsync(item.UserPermissionId, cancellationToken);

                data.AssetName = names[0];
                data.AssetTypeName = names[1];
                data.UserPermission = userPermissions;
                PagedData.Results.Add(data);
            }
            return PagedData;
        }

        public async Task<BoolResult> UpdateAsync(long id, AssetPermissionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            if (dto.AssetType == (int)AssetPermissionEnum.Page)
            {
                //if Exist
                var pageInfo = await _pageService.GetAsync(dto.AssetId, cancellationToken);
                if (pageInfo == null)
                    throw new Exception("185");//page یافت نشد

                getData.AssetType = (int)AssetPermissionEnum.Page;
            }
            else if (((int)dto.AssetType) == (int)AssetPermissionEnum.Position)
            {
                var positionInfo = await _positionService.GetAsync((int)dto.AssetId, cancellationToken);
                if (positionInfo == null)
                    throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد
                getData.AssetType = (int)AssetPermissionEnum.Position;
            }
            else if (dto.AssetType == (int)AssetPermissionEnum.Form)
            {
                //if Exist
                getData.AssetType = (int)AssetPermissionEnum.Form;
            }
            else if (dto.AssetType == (int)AssetPermissionEnum.Letter)
            {
                //if Exist
                getData.AssetType = (int)AssetPermissionEnum.Letter;
            }
            else if (dto.AssetType == (int)AssetPermissionEnum.Report)
            {
                //if Exist
                getData.AssetType = (int)AssetPermissionEnum.Report;
            }
            else if (dto.AssetType == (int)AssetPermissionEnum.Employee)
            {
                //if Exist
                getData.AssetType = (int)AssetPermissionEnum.Employee;
            }


            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.UserPermissionId = dto.UserPermissionId;
            getData.AssetId = dto.AssetId;
            getData.HasInherit = dto.HasInherit;
            getData.HasAdd = dto.HasAdd;
            getData.HasDelete = dto.HasDelete;
            getData.HasEdit = dto.HasEdit;
            getData.HasView = dto.HasView;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _assetPermissionRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionForUser(PositionPermissionVM model, CancellationToken cancellationToken)
        {
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(model.UserId, model.OrganizationId, cancellationToken);
            if (userOrganization == null)
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد

            List<Position_Get_DTO> positionDetails = new List<Position_Get_DTO>();
            AllUserAssetPermission_Input_Model allAssetPermissionModel = new AllUserAssetPermission_Input_Model()
            {
                AssetType = ((int)model.AssetPermissionEnum),
                HasInherit = true,
                IsDelete = false,
                UserOrganizationId = userOrganization.Id,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };

            var assetPermissions = await _assetPermissionRepository.GetAllUserAssetPermissionByAssetType(allAssetPermissionModel);

            AllAssetPermission_Input_Model assetModel = new AllAssetPermission_Input_Model()
            {
                IsAdmin = (bool)userOrganization.IsAdmin,
                IsEditMode = model.IsEditMode,
                OrganizationId = model.OrganizationId,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };
            positionDetails = await GetAssetPermissionDetails(assetPermissions, assetModel, cancellationToken);
            return positionDetails;
        }

        public async Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionHoldingForUser(PositionPermissionHoldingVM model, CancellationToken cancellationToken)
        {
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(model.userId, model.organizationId, cancellationToken);
            if (userOrganization == null)
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد

            var subOrgList = new List<Position_Get_DTO>();
            AllUserAssetPermission_Input_Model allAssetPermissionModel = new AllUserAssetPermission_Input_Model()
            {
                AssetType = ((int)model.AssetPermissionEnum),
                HasInherit = true,
                IsDelete = false,
                UserOrganizationId = userOrganization.Id,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };

            var assetPermissions = await _assetPermissionRepository.GetAllUserAssetPermissionByAssetType(allAssetPermissionModel);
            PositionGetByIds_Dto idsModl = new PositionGetByIds_Dto()
            {
                positionIds = assetPermissions.data.result?.Select(x => x.AssetId).ToList()
            };
            var positionList = await _positionService.GetByIds(idsModl, cancellationToken);

            var groupPositions = positionList.result.GroupBy(x => x.ParentId).ToList();
            foreach (var item in groupPositions)
            {
                List<Position_Get_DTO> positionsItem = new List<Position_Get_DTO>();
                positionsItem = item.ToList();

                var upperModel = new Position_AllUper_Input_Model()
                {
                    positionId = (int)item.Select(x => x.Id).FirstOrDefault(),
                    isDeleted = false,
                };
                var parentPosition = await _positionRepository.GetAllUperByPositionIdParams(upperModel);

                if (item.Select(x => x.Level == 1).FirstOrDefault())
                {
                    var lowerModel = new Position_AllLowerByPositionId_Input_Model()
                    {
                        isDeleted = false,
                        positionId = (int)item.Select(x => x.Id).First(),
                        type = ((int)PositionType.Department),
                    };
                    var childPosition = _positionRepository.GetAllLowerPositionsByPositionIdParams(lowerModel).Result.data.result
                        .Where(x => x.Level >= 2 && !string.IsNullOrWhiteSpace(x.Name));

                    if (childPosition != null && childPosition.Count() > 0)
                    {
                        positionsItem.AddRange((IEnumerable<Position_Get_DTO>)childPosition);
                    }
                }
                var oldSuborg = subOrgList.Where(o => o.Id == parentPosition.data.result.FirstOrDefault()?.Id).FirstOrDefault();
                if (oldSuborg != null)
                {
                    oldSuborg.Department.ForEach(x =>
                    {
                        positionsItem.ForEach(b =>
                        {
                            if ((b.Id != x.Id) && b.Level > 1)
                            {
                                oldSuborg.Department.ToList().Add(b);
                            }
                        });
                    });
                }
                else
                {
                    subOrgList.Add(new Position_Get_DTO()
                    {
                        Id = (int)(parentPosition.data.result.FirstOrDefault() != null ? parentPosition.data.result.FirstOrDefault()?.Id : 0),
                        Name = parentPosition.data.result.FirstOrDefault()?.Name,
                        Department = positionsItem,
                    });
                }
            }
            return subOrgList;
        }

        public async Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionForPosition(PositionPermissionForP_VM model, CancellationToken cancellationToken)
        {
            var positionIfno = await _positionService.GetAsync(model.PositionId, cancellationToken);
            if (positionIfno == null)
                throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد

            List<Position_Get_DTO> positionDetails = new List<Position_Get_DTO>();
            AllPositionAssetPermission_Input_Model allAssetPermissionModel = new AllPositionAssetPermission_Input_Model()
            {
                AssetType = ((int)model.AssetPermissionEnum),
                HasInherit = true,
                IsDelete = false,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize,
                OrganizationId = model.OrganizationId,
                PositionId = model.PositionId,
            };

            var assetPermissions = await _assetPermissionRepository.GetAllPositionAssetPermissionByAssetType(allAssetPermissionModel);

            AllAssetPermission_Input_Model assetModel = new AllAssetPermission_Input_Model()
            {
                IsAdmin = false,
                IsEditMode = model.IsEditMode,
                OrganizationId = model.OrganizationId,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };
            positionDetails = await GetAssetPermissionDetails(assetPermissions, assetModel, cancellationToken);
            return positionDetails;
        }

        public async Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionForOrganization(PositionPermissionForO_VM model, CancellationToken cancellationToken)
        {
            var organizationIfno = await _organizationService.GetAsync(model.OrganizationId, cancellationToken);
            if (organizationIfno == null)
                throw new Exception("146");//سازمان یافت نشد

            AllOrganizationAssetPermission_Input_Model allAssetPermissionModel = new AllOrganizationAssetPermission_Input_Model()
            {
                OrganizationId = model.OrganizationId,
                AssetType = ((int)model.AssetPermissionEnum),
                IsDelete = false,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize,
            };

            var assetPermissions = await _assetPermissionRepository.GetAllOrganizationAssetPermissionByAssetType(allAssetPermissionModel);
            List<Position_Get_DTO> positionDetails = new List<Position_Get_DTO>();

            AllAssetPermission_Input_Model assetModel = new AllAssetPermission_Input_Model()
            {
                IsAdmin = false,
                IsEditMode = model.IsEditMode,
                OrganizationId = model.OrganizationId,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };
            positionDetails = await GetAssetPermissionDetails(assetPermissions, assetModel, cancellationToken);

            return positionDetails;
        }

        private async Task<List<Position_Get_DTO>> GetAssetPermissionDetails(SPResult<AssetPermission_List_Model> assetPermissions, AllAssetPermission_Input_Model model, CancellationToken cancellationToken)
        {
            List<Position_Get_DTO> positionDetails = new List<Position_Get_DTO>();

            #region AdminOrAllAccess
            if (model.IsAdmin || assetPermissions.data.result
                .Any(x => x.AssetType == ((int)AssetPermissionEnum.Position) && x.AssetId == -1))
            {
                if (model.IsEditMode)//برای دسترسی دادن
                {
                    positionDetails.Add(new Position_Get_DTO()
                    {
                        Id = -1,
                        Name = "همه",
                        Color = "000"
                    });
                    positionDetails.Add(new Position_Get_DTO()
                    {
                        Id = -2,
                        Name = "مدیریت",
                        Color = "000"
                    });
                    PositionGetByParam_DTO positionModel = new PositionGetByParam_DTO()
                    {
                        organizationId = model.OrganizationId,
                        isDeleted = false,
                        type = (int)AssetPermissionEnum.Position,
                        pageSize = model.PageSize,
                        pageIndex = model.PageIndex
                    };
                    var positions = await _positionService.GetByParams(positionModel);
                    positionDetails.AddRange(positions.data.result.ToList());
                }
                else
                {
                    positionDetails.Add(new Position_Get_DTO()
                    {
                        Id = -1,
                        Name = "همه",
                        Color = "000"
                    });
                }
            }
            #endregion AdminOrAllAccess

            #region OtherWithManagerUnit
            else
            {
                if (assetPermissions.data.result
                .Any(x => x.AssetType == ((int)AssetPermissionEnum.Position) && x.AssetId == -2))
                {
                    positionDetails.Add(new Position_Get_DTO()
                    {
                        Id = -2,
                        Name = "مدیریت",
                        Color = "000"
                    });
                }

                PositionGetByIds_Dto idsModl = new PositionGetByIds_Dto()
                {
                    positionIds = assetPermissions.data.result?.Select(x => x.AssetId).ToList()
                };
                var positions = await _positionService.GetByIds(idsModl, cancellationToken);

                positionDetails.AddRange(positions.result);
            }
            #endregion OtherWithManagerUnit

            return positionDetails;
        }

        public async Task<PagedResult<Page_Get_DTO>> GetPagePermissionForUser(PagePermissionVM model, CancellationToken cancellationToken)
        {
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(model.UserId, model.OrganizationId, cancellationToken);
            if (userOrganization == null)
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد

            List<Page_Get_DTO> pages = new List<Page_Get_DTO>();
            if (userOrganization.IsAdmin != null && (bool)userOrganization.IsAdmin)
            {
                PageListFilterVM filters = new PageListFilterVM()
                {

                };
                var getData = await _pageService.ListAsync(filters, model.PageSize, model.PageIndex, cancellationToken);
                if (getData.Results.Count <= 0)
                    return null;

                PagedResult<Page_Get_DTO> PagedData = new PagedResult<Page_Get_DTO>
                {
                    CurrentPage = getData.CurrentPage,
                    PageCount = getData.PageCount,
                    PageSize = getData.PageSize,
                    RowCount = getData.RowCount,
                    TotalCount = getData.TotalCount
                };
                foreach (var item in getData.Results)
                {
                    var data = item.Adapt<Page_Get_DTO>();
                    if (!string.IsNullOrWhiteSpace(data.Name))
                        data.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
                return PagedData;
            }
            else
            {
                AllUserAssetPermission_Input_Model allAssetPermissionModel = new AllUserAssetPermission_Input_Model()
                {
                    AssetType = ((int)AssetPermissionEnum.Page),
                    HasInherit = true,
                    IsDelete = false,
                    UserOrganizationId = userOrganization.Id,
                    PageIndex = model.PageIndex,
                    PageSize = model.PageSize
                };

                var assetPermissions = await _assetPermissionRepository.GetAllUserAssetPermissionByAssetType(allAssetPermissionModel);

                AllAssetPermission_Input_Model allAssetModel = new AllAssetPermission_Input_Model()
                {
                    IsAdmin = false,
                    IsEditMode = false,
                    OrganizationId = model.OrganizationId,
                    PageIndex = model.PageIndex,
                    PageSize = model.PageSize
                };
                var result = await GetPageAssetPermissionDetails(assetPermissions, allAssetModel, cancellationToken);
                return result;
            }
        }

        public async Task<PagedResult<Page_Get_DTO>> GetPagePermissionForPosition(PagenPermissionForP_VM model, CancellationToken cancellationToken)
        {
            var positionIfno = await _positionService.GetAsync(model.PositionId, cancellationToken);
            if (positionIfno == null)
                throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد

            AllPositionAssetPermission_Input_Model allAssetPermissionModel = new AllPositionAssetPermission_Input_Model()
            {
                OrganizationId = model.OrganizationId,
                PositionId = model.PositionId,
                AssetType = ((int)AssetPermissionEnum.Page),
                HasInherit = true,
                IsDelete = false,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };

            var assetPermissions = await _assetPermissionRepository.GetAllPositionAssetPermissionByAssetType(allAssetPermissionModel);
            AllAssetPermission_Input_Model allAssetModel = new AllAssetPermission_Input_Model()
            {
                IsAdmin = false,
                IsEditMode = false,
                OrganizationId = model.OrganizationId,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };
            var result = await GetPageAssetPermissionDetails(assetPermissions, allAssetModel, cancellationToken);
            return result;

        }

        public async Task<PagedResult<Page_Get_DTO>> GetPagePermissionForOrganization(PagenPermissionForO_VM model, CancellationToken cancellationToken)
        {
            var organizationIfno = await _organizationService.GetAsync(model.OrganizationId, cancellationToken);
            if (organizationIfno == null)
                throw new Exception("146");//سازمان یافت نشد

            AllOrganizationAssetPermission_Input_Model allAssetPermissionModel = new AllOrganizationAssetPermission_Input_Model()
            {
                OrganizationId = model.OrganizationId,
                AssetType = ((int)AssetPermissionEnum.Page),
                IsDelete = false,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };

            var assetPermissions = await _assetPermissionRepository.GetAllOrganizationAssetPermissionByAssetType(allAssetPermissionModel);
            AllAssetPermission_Input_Model allAssetModel = new AllAssetPermission_Input_Model()
            {
                IsAdmin = false,
                IsEditMode = false,
                OrganizationId = model.OrganizationId,
                PageIndex = model.PageIndex,
                PageSize = model.PageSize
            };
            var result = await GetPageAssetPermissionDetails(assetPermissions, allAssetModel, cancellationToken);
            return result;
        }
        private async Task<PagedResult<Page_Get_DTO>> GetPageAssetPermissionDetails(SPResult<AssetPermission_List_Model> assetPermissions, AllAssetPermission_Input_Model model, CancellationToken cancellationToken)
        {
            var pageIds = assetPermissions.data.result.Select(x => x.AssetId).ToList();
            PageGetByIds_Dto pageModel = new PageGetByIds_Dto()
            {
                positionIds = pageIds,
            };
            var getData = await _pageService.GetByIds(pageModel, cancellationToken);
            PagedResult<Page_Get_DTO> PagedData = new PagedResult<Page_Get_DTO>
            {
                CurrentPage = (int)model.PageIndex,
                PageCount = getData.totalCount,
                PageSize = (int)model.PageSize,
                RowCount = (int)model.PageSize,
                TotalCount = getData.totalCount,
            };
            foreach (var item in getData.result)
            {
                var data = item.Adapt<Page_Get_DTO>();
                PagedData.Results.Add(data);
            }
            return PagedData;
        }

        public async Task<BoolResult> CreateOrUpdateAssetPermissionForUser(UserAssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            if (model == null)
                throw new Exception("187");//ورودی نمیتواند خالی باشد

            AssetPermissionCreateModel createModel = new AssetPermissionCreateModel()
            {
                UserPermissionType = UserPermissionEnum.User,
                UserPermissionId = model.UserId,
                Employee = model.Employee,
                ExpireDate = model.ExpireDate,
                Form = model.Form,
                Letter = model.Letter,
                Page = model.Page,
                Position = model.Position,
                Report = model.Report,
            };
            await CreateOrUpdateAssetPermission(createModel, cancellationToken);

            #region sendSms
            //send sms ToUser
            #endregion//ToDo
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> CreateOrUpdateAssetPermissionForPosition(PositionAssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            if (model == null)
                throw new Exception("187");//ورودی نمیتواند خالی باشد

            AssetPermissionCreateModel createModel = new AssetPermissionCreateModel()
            {
                UserPermissionType = UserPermissionEnum.Position,
                UserPermissionId = model.PositionId,
                Employee = model.Employee,
                ExpireDate = model.ExpireDate,
                Form = model.Form,
                Letter = model.Letter,
                Page = model.Page,
                Position = model.Position,
                Report = model.Report,
            };
            await CreateOrUpdateAssetPermission(createModel, cancellationToken);

            PositionFirstBossDto bossDto = new PositionFirstBossDto()
            {
                positionId = model.PositionId,
                type = ((int)PositionType.Department)
            };

            #region sendSms
            var bossPosition = await _userPositionService.GetFirstBossinChart(bossDto);
            var bossId = bossPosition.data.UserId;
            if (bossId > 0)
            {
                //send sms to bossPosition
            }
            #endregion//ToDo

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> CreateOrUpdateAssetPermissionForOrganization(OrganizationAssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            if (model == null)
                throw new Exception("187");//ورودی نمیتواند خالی باشد

            AssetPermissionCreateModel createModel = new AssetPermissionCreateModel()
            {
                UserPermissionType = UserPermissionEnum.Organization,
                UserPermissionId = model.OrganizationId,
                Employee = model.Employee,
                ExpireDate = model.ExpireDate,
                Form = model.Form,
                Letter = model.Letter,
                Page = model.Page,
                Position = model.Position,
                Report = model.Report,
            };
            await CreateOrUpdateAssetPermission(createModel, cancellationToken);

            #region sendSms
            #endregion//ToDo
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        private async Task<BoolResult> CreateOrUpdateAssetPermission(AssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            if (model == null)
                throw new Exception("187");//ورودی نمیتواند خالی باشد
            if (model.ExpireDate <= DateTime.Now)
                throw new Exception("188");//تاریخ انقضا نامعتبر است
            UserPermissionOutputDTO userPermission = new UserPermissionOutputDTO();
            int userPermissionId = 0;

            if (model.UserPermissionType == UserPermissionEnum.User)
            {
                var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(model.UserPermissionId, _requestInfo.OrganizationId, cancellationToken);
                if (userOrganization == null)
                    throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد

                userPermission = await _userPermissionService.GetByTypeAsync(userOrganization.Id, UserPermissionEnum.User, cancellationToken);
                if (userPermission != null)
                {
                    userPermissionId = (int)userPermission.Id;
                }
                else
                {
                    UserPermissionInsertInputVM inputVM = new UserPermissionInsertInputVM()
                    {
                        ExpireDate = model.ExpireDate,
                        UserOrganizationId = userOrganization.Id,
                        OrganizationId = null,
                        PositionId = null
                    };
                    var data = await _userPermissionService.CreateAsync(inputVM, cancellationToken);
                    if (data.Data > 0)
                    {
                        userPermissionId = data.Data;
                    }
                }
            }
            else if (model.UserPermissionType == UserPermissionEnum.Position)
            {
                var positionInfo = await _positionService.GetAsync((int)model.UserPermissionId, cancellationToken);
                if (positionInfo == null)
                    throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد

                userPermission = await _userPermissionService.GetByTypeAsync(positionInfo.Id, UserPermissionEnum.Position, cancellationToken);
                if (userPermission != null)
                {
                    userPermissionId = (int)userPermission.Id;
                }
                else
                {
                    UserPermissionInsertInputVM inputVM = new UserPermissionInsertInputVM()
                    {
                        ExpireDate = model.ExpireDate,
                        UserOrganizationId = null,
                        OrganizationId = null,
                        PositionId = positionInfo.Id,
                    };
                    var data = await _userPermissionService.CreateAsync(inputVM, cancellationToken);
                    if (data.Data > 0)
                    {
                        userPermissionId = data.Data;
                    }
                }
            }
            else if (model.UserPermissionType == UserPermissionEnum.Organization)
            {
                var orgInfo = await _organizationService.GetAsync((int)model.UserPermissionId, cancellationToken);
                if (orgInfo == null)
                    throw new Exception("146");//سازمان یافت نشد

                userPermission = await _userPermissionService.GetByTypeAsync(orgInfo.Id, UserPermissionEnum.Organization, cancellationToken);
                if (userPermission != null)
                {
                    userPermissionId = (int)userPermission.Id;
                }
                else
                {
                    UserPermissionInsertInputVM inputVM = new UserPermissionInsertInputVM()
                    {
                        ExpireDate = model.ExpireDate,
                        UserOrganizationId = null,
                        OrganizationId = orgInfo.Id,
                        PositionId = null,
                    };
                    var data = await _userPermissionService.CreateAsync(inputVM, cancellationToken);
                    if (data.Data > 0)
                    {
                        userPermissionId = data.Data;
                    }
                }
            }

            if (model.Position.Count() > 0 && model.Position[0].Id > 0)
            {
                await DeleteByUserPermissionIdAsync(userPermissionId, ((int)AssetPermissionEnum.Position), cancellationToken);

                foreach (var item in model.Position)
                {
                    if (item.Id > 0)
                    {
                        AssetPermissionInsertInputVM craeteModel = new AssetPermissionInsertInputVM()
                        {
                            UserPermissionId = userPermissionId,
                            AssetId = item.Id,
                            AssetType = ((int)AssetPermissionEnum.Position),
                            HasAdd = item.HasAdd,
                            HasDelete = item.HasDelete,
                            HasEdit = item.HasEdit,
                            HasInherit = item.HasInherit,
                            HasView = item.HasView,
                        };
                        await CreateAsync(craeteModel, cancellationToken);
                    }
                }
            }
            if (model.Employee.Count() > 0 && model.Employee[0].Id > 0)
            {
                await DeleteByUserPermissionIdAsync(userPermissionId, ((int)AssetPermissionEnum.Employee), cancellationToken);

                foreach (var item in model.Employee)
                {
                    if (item.Id > 0)
                    {
                        AssetPermissionInsertInputVM craeteModel = new AssetPermissionInsertInputVM()
                        {
                            UserPermissionId = userPermissionId,
                            AssetId = item.Id,
                            AssetType = ((int)AssetPermissionEnum.Employee),
                            HasAdd = item.HasAdd,
                            HasDelete = item.HasDelete,
                            HasEdit = item.HasEdit,
                            HasInherit = item.HasInherit,
                            HasView = item.HasView,
                        };
                        await CreateAsync(craeteModel, cancellationToken);
                    }
                }
            }
            if (model.Page.Count() > 0 && model.Page[0].Id > 0)
            {
                await DeleteByUserPermissionIdAsync(userPermissionId, ((int)AssetPermissionEnum.Page), cancellationToken);

                foreach (var item in model.Page)
                {
                    if (item.Id > 0)
                    {
                        AssetPermissionInsertInputVM craeteModel = new AssetPermissionInsertInputVM()
                        {
                            UserPermissionId = userPermissionId,
                            AssetId = item.Id,
                            AssetType = ((int)AssetPermissionEnum.Page),
                            HasAdd = item.HasAdd,
                            HasDelete = item.HasDelete,
                            HasEdit = item.HasEdit,
                            HasInherit = item.HasInherit,
                            HasView = item.HasView,
                        };
                        await CreateAsync(craeteModel, cancellationToken);
                    }
                }
            }
            if (model.Form.Count() > 0 && model.Form[0].Id > 0)
            {
                await DeleteByUserPermissionIdAsync(userPermissionId, ((int)AssetPermissionEnum.Form), cancellationToken);

                foreach (var item in model.Form)
                {
                    if (item.Id > 0)
                    {
                        AssetPermissionInsertInputVM craeteModel = new AssetPermissionInsertInputVM()
                        {
                            UserPermissionId = userPermissionId,
                            AssetId = item.Id,
                            AssetType = ((int)AssetPermissionEnum.Form),
                            HasAdd = item.HasAdd,
                            HasDelete = item.HasDelete,
                            HasEdit = item.HasEdit,
                            HasInherit = item.HasInherit,
                            HasView = item.HasView,
                        };
                        await CreateAsync(craeteModel, cancellationToken);
                    }
                }
            }
            if (model.Letter.Count() > 0 && model.Letter[0].Id > 0)
            {
                await DeleteByUserPermissionIdAsync(userPermissionId, ((int)AssetPermissionEnum.Letter), cancellationToken);

                foreach (var item in model.Letter)
                {
                    if (item.Id > 0)
                    {
                        AssetPermissionInsertInputVM craeteModel = new AssetPermissionInsertInputVM()
                        {
                            UserPermissionId = userPermissionId,
                            AssetId = item.Id,
                            AssetType = ((int)AssetPermissionEnum.Letter),
                            HasAdd = item.HasAdd,
                            HasDelete = item.HasDelete,
                            HasEdit = item.HasEdit,
                            HasInherit = item.HasInherit,
                            HasView = item.HasView,
                        };
                        await CreateAsync(craeteModel, cancellationToken);
                    }
                }
            }
            if (model.Report.Count() > 0 && model.Report[0].Id > 0)
            {
                await DeleteByUserPermissionIdAsync(userPermissionId, ((int)AssetPermissionEnum.Report), cancellationToken);

                foreach (var item in model.Report)
                {
                    if (item.Id > 0)
                    {
                        AssetPermissionInsertInputVM craeteModel = new AssetPermissionInsertInputVM()
                        {
                            UserPermissionId = userPermissionId,
                            AssetId = item.Id,
                            AssetType = ((int)AssetPermissionEnum.Report),
                            HasAdd = item.HasAdd,
                            HasDelete = item.HasDelete,
                            HasEdit = item.HasEdit,
                            HasInherit = item.HasInherit,
                            HasView = item.HasView,
                        };
                        await CreateAsync(craeteModel, cancellationToken);
                    }
                }
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteByUserPermissionIdAsync(long userPermissionId, int assetType, CancellationToken cancellationToken)
        {
            AssetPermissionParam_Input_Model model = new AssetPermissionParam_Input_Model()
            {
                PageIndex = 1,
                PageSize = int.MaxValue,
                UserPermissionId = userPermissionId,
                AssetType = assetType,
                IsDeleted = false,
            };
            var getData = await _assetPermissionRepository.GetByParams(model);
            if (getData == null || getData.data.totalCount == 0)
                return null;

            foreach (var item in getData.data.result)
            {
                AssetPermission assetPermission = item.Adapt<AssetPermission>();
                assetPermission.DeletedOnDate = DateTime.Now;
                assetPermission.DeletedByUserId = _requestInfo.UserId;
                assetPermission.IsDelete = true;

                using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    await _assetPermissionRepository.UpdateAsync(assetPermission, cancellationToken);
                    transaction.Complete();
                }
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserAssetPermissionOutputModel> GetAllAssetPermissionForUser(UserAssetPermissionGet model, CancellationToken cancellationToken)
        {
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(model.UserId, _requestInfo.OrganizationId, cancellationToken);
            if (userOrganization == null)
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد

            UserAssetPermissionOutputModel outputModel = new UserAssetPermissionOutputModel();
            outputModel.ProviderPermission = new UserAssetPermission();
            outputModel.ReceiverPermission = new UserAssetPermission();

            //Receiver
            #region PositionPermission
            PositionPermissionVM permissionP_ReceiverVM = new PositionPermissionVM()
            {
                UserId = model.UserId,
                AssetPermissionEnum = AssetPermissionEnum.Position,
                IsEditMode = false,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var positionReceiver = await GetEmployeeAndPositionPermissionForUser(permissionP_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.PositionPermission = positionReceiver;
            #endregion

            #region EmployeePermission
            PositionPermissionVM permissionE_ReceiverVM = new PositionPermissionVM()
            {
                AssetPermissionEnum = AssetPermissionEnum.Employee,
                IsEditMode = false,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
                UserId = model.UserId,
            };
            var employeeReceiver = await GetEmployeeAndPositionPermissionForUser(permissionE_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.EmployeePermission = employeeReceiver;
            #endregion

            #region PagePermission
            PagePermissionVM permissionPage_ReceiverVM = new PagePermissionVM()
            {
                UserId = model.UserId,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var pageReceiver = await GetPagePermissionForUser(permissionPage_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.PagePermission = pageReceiver.Results.ToList();
            #endregion

            #region FormPermission
            #endregion//ToDo

            #region ReportPermission
            #endregion//ToDo

            #region LetterPermission
            #endregion//ToDo


            //Provider
            var organization = await _organizationService.GetAsync(_requestInfo.OrganizationId, cancellationToken);
            if (organization == null)
                throw new Exception("146");//سازمان یافت نشد
            var isHolding = organization.IsHolding != null ? organization.IsHolding : false;
            var providerAssets = await GetProviderAssetPermission((bool)isHolding, (bool)userOrganization.IsAdmin, cancellationToken);
            outputModel.ProviderPermission = providerAssets;

            return outputModel;
        }

        public async Task<UserAssetPermissionOutputModel> GetAllAssetPermissionForPosition(PositionAssetPermissionGet model, CancellationToken cancellationToken)
        {
            var positionInfo = await _positionService.GetAsync(model.PositionId, cancellationToken);
            if (positionInfo == null)
                throw new Exception("175");//پوزیشن مورد نظر معتبر نمیباشد

            UserAssetPermissionOutputModel outputModel = new UserAssetPermissionOutputModel();
            outputModel.ProviderPermission = new UserAssetPermission();
            outputModel.ReceiverPermission = new UserAssetPermission();

            //Receiver
            #region PositionPermission
            PositionPermissionForP_VM permissionP_ReceiverVM = new PositionPermissionForP_VM()
            {
                PositionId = model.PositionId,
                AssetPermissionEnum = AssetPermissionEnum.Position,
                IsEditMode = false,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var positionReceiver = await GetEmployeeAndPositionPermissionForPosition(permissionP_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.PositionPermission = positionReceiver;
            #endregion

            #region EmployeePermission
            PositionPermissionForP_VM permissionE_ReceiverVM = new PositionPermissionForP_VM()
            {
                AssetPermissionEnum = AssetPermissionEnum.Employee,
                IsEditMode = false,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
                PositionId = model.PositionId,
            };
            var employeeReceiver = await GetEmployeeAndPositionPermissionForPosition(permissionE_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.EmployeePermission = employeeReceiver;
            #endregion

            #region PagePermission
            PagenPermissionForP_VM permissionPage_ReceiverVM = new PagenPermissionForP_VM()
            {
                PositionId = model.PositionId,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var pageReceiver = await GetPagePermissionForPosition(permissionPage_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.PagePermission = pageReceiver.Results.ToList();
            #endregion

            #region FormPermission
            #endregion//ToDo

            #region ReportPermission
            #endregion//ToDo

            #region LetterPermission
            #endregion//ToDo


            //Provider
            var organization = await _organizationService.GetAsync(_requestInfo.OrganizationId, cancellationToken);
            if (organization == null)
                throw new Exception("146");//سازمان یافت نشد
            var isHolding = organization.IsHolding != null ? organization.IsHolding : false;
            var providerAssets = await GetProviderAssetPermission((bool)isHolding, false, cancellationToken);
            outputModel.ProviderPermission = providerAssets;

            return outputModel;
        }

        public async Task<UserAssetPermissionOutputModel> GetAllAssetPermissionForOrganization(OrganizationAssetPermissionGet model, CancellationToken cancellationToken)
        {
            var organizationIfno = await _organizationService.GetAsync(model.OrganizationId, cancellationToken);
            if (organizationIfno == null)
                throw new Exception("146");//سازمان یافت نشد

            UserAssetPermissionOutputModel outputModel = new UserAssetPermissionOutputModel();
            outputModel.ProviderPermission = new UserAssetPermission();
            outputModel.ReceiverPermission = new UserAssetPermission();

            //Receiver
            #region PositionPermission
            PositionPermissionForO_VM permissionP_ReceiverVM = new PositionPermissionForO_VM()
            {
                AssetPermissionEnum = AssetPermissionEnum.Position,
                IsEditMode = false,
                OrganizationId = model.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var positionReceiver = await GetEmployeeAndPositionPermissionForOrganization(permissionP_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.PositionPermission = positionReceiver;
            #endregion

            #region EmployeePermission
            PositionPermissionForO_VM permissionE_ReceiverVM = new PositionPermissionForO_VM()
            {
                AssetPermissionEnum = AssetPermissionEnum.Employee,
                IsEditMode = false,
                OrganizationId = model.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var employeeReceiver = await GetEmployeeAndPositionPermissionForOrganization(permissionE_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.EmployeePermission = employeeReceiver;
            #endregion

            #region PagePermission
            PagenPermissionForO_VM permissionPage_ReceiverVM = new PagenPermissionForO_VM()
            {
                OrganizationId = model.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var pageReceiver = await GetPagePermissionForOrganization(permissionPage_ReceiverVM, cancellationToken);
            outputModel.ReceiverPermission.PagePermission = pageReceiver.Results.ToList();
            #endregion

            #region FormPermission
            #endregion//ToDo

            #region ReportPermission
            #endregion//ToDo

            #region LetterPermission
            #endregion//ToDo


            //Provider
            var organization = await _organizationService.GetAsync(_requestInfo.OrganizationId, cancellationToken);
            if (organization == null)
                throw new Exception("146");//سازمان یافت نشد
            var isHolding = organization.IsHolding != null ? organization.IsHolding : false;
            var providerAssets = await GetProviderAssetPermission((bool)isHolding, false, cancellationToken);
            outputModel.ProviderPermission = providerAssets;

            return outputModel;
        }
        private async Task<UserAssetPermission> GetProviderAssetPermission(bool isHolding, bool isAdmin, CancellationToken cancellationToken)
        {
            UserAssetPermission outputProvider = new UserAssetPermission();

            #region PositionPermissionProvider

            if (isHolding)
            {
                PositionPermissionHoldingVM holdingVM = new PositionPermissionHoldingVM()
                {
                    AssetPermissionEnum = AssetPermissionEnum.Position,
                    organizationId = _requestInfo.OrganizationId,
                    PageIndex = 1,
                    PageSize = int.MaxValue,
                    userId = _requestInfo.UserId,
                };
                if (isAdmin)
                {
                    var positions = await GetEmployeeAndPositionPermissionHoldingForAdminUser(holdingVM, cancellationToken);
                    var positionResult = positions.Adapt<List<Position_Get_DTO>>();
                    outputProvider.PositionPermission = positionResult;
                }
                else
                {
                    var positions = await GetEmployeeAndPositionPermissionHoldingForUser(holdingVM, cancellationToken);
                    outputProvider.PositionPermission = positions;
                }
            }
            else
            {
                PositionPermissionVM permissionP_ProviderVM = new PositionPermissionVM()
                {
                    UserId = _requestInfo.UserId,
                    AssetPermissionEnum = AssetPermissionEnum.Position,
                    IsEditMode = true,
                    OrganizationId = _requestInfo.OrganizationId,
                    PageIndex = 1,
                    PageSize = int.MaxValue,
                };
                var positionProvider = await GetEmployeeAndPositionPermissionForUser(permissionP_ProviderVM, cancellationToken);
                outputProvider.PositionPermission = positionProvider;
            }
            #endregion

            #region EmployeePermissionProvider
            if (isHolding)
            {
                PositionPermissionHoldingVM holdingVM = new PositionPermissionHoldingVM()
                {
                    AssetPermissionEnum = AssetPermissionEnum.Employee,
                    organizationId = _requestInfo.OrganizationId,
                    PageIndex = 1,
                    PageSize = int.MaxValue,
                    userId = _requestInfo.UserId,
                };
                if (isAdmin)
                {
                    var employees = await GetEmployeeAndPositionPermissionHoldingForAdminUser(holdingVM, cancellationToken);
                    var employeeResult = employees.Adapt<List<Position_Get_DTO>>();
                    outputProvider.EmployeePermission = employeeResult;
                }
                else
                {
                    var positions = await GetEmployeeAndPositionPermissionHoldingForUser(holdingVM, cancellationToken);
                    outputProvider.PositionPermission = positions;
                }
            }
            else
            {
                PositionPermissionVM permissionE_ProviderVM = new PositionPermissionVM()
                {
                    UserId = _requestInfo.UserId,
                    AssetPermissionEnum = AssetPermissionEnum.Employee,
                    IsEditMode = true,
                    OrganizationId = _requestInfo.OrganizationId,
                    PageIndex = 1,
                    PageSize = int.MaxValue,
                };
                var employeeProvider = await GetEmployeeAndPositionPermissionForUser(permissionE_ProviderVM, cancellationToken);
                outputProvider.EmployeePermission = employeeProvider;
            }
            #endregion

            #region PagePermissionProvider
            PagePermissionVM permissionPage_ProviderVM = new PagePermissionVM()
            {
                UserId = _requestInfo.UserId,
                OrganizationId = _requestInfo.OrganizationId,
                PageIndex = 1,
                PageSize = int.MaxValue,
            };
            var PageProvider = await GetPagePermissionForUser(permissionPage_ProviderVM, cancellationToken);
            outputProvider.PagePermission = PageProvider.Results.ToList();
            #endregion

            #region FormPermissionProvider
            #endregion//ToDo

            #region ReportPermissionProvider
            #endregion//ToDo

            #region LetterPermissionProvider
            #endregion//ToDo

            return outputProvider;
        }

        public async Task<List<PositionDto>> GetEmployeeAndPositionPermissionHoldingForAdminUser(PositionPermissionHoldingVM model, CancellationToken cancellationToken)
        {
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(model.userId, model.organizationId, cancellationToken);
            if (userOrganization == null)
                throw new Exception("172");//کد ارگان کاربر مورد نظر معتبر نمیباشد

            PositionGetByParam_DTO param = new PositionGetByParam_DTO()
            {
                organizationId = model.organizationId,
                isDeleted = false,
                pageIndex = 1,
                pageSize = int.MaxValue,
            };
            var positions = await _positionService.GetByParams(param);

            var roots = positions.data.result
                .Where(x => x.Type == ((int)PositionType.SubOrg)).ToList()
                .Adapt<List<PositionDto>>();
            var positionList = positions.data.result.Adapt<List<PositionDto>>();

            var lookup = positionList.ToLookup(p => p.ParentId);


            foreach (var root in roots)
            {
                BuildDepartmentTree(root, lookup);
            }
            return roots;
        }

        private void BuildDepartmentTree(PositionDto parent, ILookup<int?, PositionDto> lookup)
        {
            var department = lookup[parent.Id].ToList();
            parent.Department = department;

            foreach (var child in department)
            {
                BuildDepartmentTree(child, lookup);
            }
        }
    }
}
