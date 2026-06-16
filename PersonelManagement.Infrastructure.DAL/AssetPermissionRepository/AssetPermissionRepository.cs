using GetWay.Share.Model.GeneralModels.CommonModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class AssetPermissionRepository : Repository<AssetPermission>, IAssetPermissionRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssetPermissionRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<AssetPermission>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<SPResult<AssetPermission_List_Model>> GetByParams(AssetPermissionParam_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<AssetPermission_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAssetPermissionByParams]", model);
            return new SPResult<AssetPermission_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new AssetPermission_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<AssetPermission_List_Model>> GetAllUserAssetPermissionByAssetType(AllUserAssetPermission_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<AssetPermission_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllUserAssetPermission]", model);
            return new SPResult<AssetPermission_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new AssetPermission_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<AssetPermission_List_Model>> GetAllPositionAssetPermissionByAssetType(AllPositionAssetPermission_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<AssetPermission_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllPositionAssetPermission]", model);
            return new SPResult<AssetPermission_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new AssetPermission_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }

        public async Task<SPResult<AssetPermission_List_Model>> GetAllOrganizationAssetPermissionByAssetType(AllOrganizationAssetPermission_Input_Model model)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<AssetPermission_Get_Model, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAllOrganizationAssetPermission]", model);
            return new SPResult<AssetPermission_List_Model>
            {
                isSuccessful = result.isSuccessful,
                data = new AssetPermission_List_Model
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords,
                }
            };
        }
    }
}
