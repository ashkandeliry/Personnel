using GetWay.Share.Model.Personel.Core.Model;
using GetWay.Share.Model.Personel.Core.Model.PageVM;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;


namespace PersonelManagement.Core.Service
{
    public interface IAssetPermissionService //: IService<AssetPermission, AssetPermissionInsertInputVM, BoolResult, AssetPermissionUpdateInputVM, BoolResult, object, BoolResult, object, AssetPermissionOutputDTO, AssetPermissionListFilterVM, AssetPermissionOutputDTO>
    {
        public Task<BoolResult> CreateAsync(AssetPermissionInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, AssetPermissionUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteByUserPermissionIdAsync(long userPermissionId,int assetType, CancellationToken cancellationToken);
        public Task<PagedResult<AssetPermissionOutputDTO>> ListAsync(AssetPermissionListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<AssetPermissionOutputDTO> GetAsync(long id, CancellationToken cancellationToken);
        Task<List<PositionDto>> GetEmployeeAndPositionPermissionHoldingForAdminUser(PositionPermissionHoldingVM model, CancellationToken cancellationToken);

        /// <summary>
        /// 1-لیست واحدهای سازمانی برای دسترسی دهنده (دسترسی کل ندارد) در حالت هلدینگی
        /// 2-لیست صفحه کارمندان برای دسترسی دهنده (دسترسی کل ندارد) در حالت هلدینگی
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionHoldingForUser(PositionPermissionHoldingVM model,CancellationToken cancellationToken);
       
        
        /// <summary>
        /// 1- لیست دسترسی های واحد برای دسترسی دهنده (دسترسی کل داشته باشد یا نه) در حالت غیرهلدینگی
        ///2- لیست دسترسی های واحد برای دسترسی گیرنده(دسترسی کل داشته باشد یا نه) هم هلدینگی و هم غیرهلدینگی
        ///3- لیست دسترسی های صفحه کارمندان برای دسترسی دهنده(دسترسی کل داشته باشد یا ن) در حالت غیرهلدینگی
        ///4-  لیست دسترسی های صفحه کارمندان برای دسترسی گیرنده(دسترسی کل داشته باشد یا ن) هم هلدینگی و هم غیرهلدینگی
        /// </summary>
        /// <param name="model"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionForUser(PositionPermissionVM model, CancellationToken cancellationToken);//لیست واحدهای سازمانی و صفحه کارمندان در حالت غیرهلدینگی برای دسترسی دهنده و دسترسی گیرنده
        Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionForPosition(PositionPermissionForP_VM model, CancellationToken cancellationToken);//لیست واحدهای سازمانی و صفحه کارمندان در حالت غیرهلدینگی برای دسترسی دهنده و دسترسی گیرنده
        Task<List<Position_Get_DTO>> GetEmployeeAndPositionPermissionForOrganization(PositionPermissionForO_VM model, CancellationToken cancellationToken);//لیست واحدهای سازمانی و صفحه کارمندان در حالت غیرهلدینگی برای دسترسی دهنده و دسترسی گیرنده
        Task<PagedResult<Page_Get_DTO>> GetPagePermissionForUser(PagePermissionVM model, CancellationToken cancellationToken);
        Task<PagedResult<Page_Get_DTO>> GetPagePermissionForPosition(PagenPermissionForP_VM model, CancellationToken cancellationToken);
        Task<PagedResult<Page_Get_DTO>> GetPagePermissionForOrganization(PagenPermissionForO_VM model, CancellationToken cancellationToken);

        Task<BoolResult> CreateOrUpdateAssetPermissionForUser(UserAssetPermissionCreateModel model,CancellationToken cancellationToken);
        Task<BoolResult> CreateOrUpdateAssetPermissionForPosition(PositionAssetPermissionCreateModel model,CancellationToken cancellationToken);
        Task<BoolResult> CreateOrUpdateAssetPermissionForOrganization(OrganizationAssetPermissionCreateModel model,CancellationToken cancellationToken);

        Task<UserAssetPermissionOutputModel> GetAllAssetPermissionForUser(UserAssetPermissionGet model,CancellationToken cancellationToken);
        Task<UserAssetPermissionOutputModel> GetAllAssetPermissionForPosition(PositionAssetPermissionGet model,CancellationToken cancellationToken);
        Task<UserAssetPermissionOutputModel> GetAllAssetPermissionForOrganization(OrganizationAssetPermissionGet model,CancellationToken cancellationToken);
    }
}
