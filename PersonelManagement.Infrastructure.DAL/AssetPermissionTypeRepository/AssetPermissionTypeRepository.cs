using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.QueryHelper;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class AssetPermissionTypeRepository : Repository<AssetPermissionType>, IAssetPermissionTypeRepository
    {
        private readonly IPositionService _positionService;
        private readonly IPageRepository _pageRepository;
        private IUnitOfWork _unitOfWork;

        public AssetPermissionTypeRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo, IPositionService positionServic,
            IPageRepository pageRepository, IUnitOfWork unitOfWork) : base(dbContext, requestInfo)
        {
            _positionService = positionServic;
            _pageRepository = pageRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<string>> GetAssetName(int assetType, int assetId, CancellationToken cancellationToken)
        {
            List<string> names = new List<string>();
            if (assetType == ((int)AssetPermissionEnum.Page))
            {
                var pageInfo = await _pageRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { assetId });
                var assetName = pageInfo != null ? pageInfo.Name : "";
                var assetTypeName = AssetPermissionEnum.Page.ToString();
                names.Add(assetName);
                names.Add(assetTypeName);
            }
            else if (assetType == ((int)AssetPermissionEnum.Position))
            {
                var positionInfo = await _positionService.GetAsync(assetId, cancellationToken);
                var assetName = positionInfo != null ? positionInfo.Name : "";
                var assetTypeName = AssetPermissionEnum.Position.ToString();
                names.Add(assetName);
                names.Add(assetTypeName);
            }
            else if (assetType == ((int)AssetPermissionEnum.Employee))
            {
                //GetEmployeAssetName
                var employeeInfo = await _positionService.GetAsync(assetId, cancellationToken);
                var assetName = employeeInfo != null ? employeeInfo.Name : "";
                var assetTypeName = AssetPermissionEnum.Position.ToString();
                names.Add(assetName);
                names.Add(assetTypeName);
            }
            else if (assetType == ((int)AssetPermissionEnum.Form))
            {
                //GetFormAssetName
            }
            else if (assetType == ((int)AssetPermissionEnum.Letter))
            {
                //GetLetterAssetName
            }
            else if (assetType == ((int)AssetPermissionEnum.Report))
            {
                //GetReportAssetName
            }
            return names;

        }

        public async Task<AssetPermissionType> GetByAssetTypeAndAssetId(int assetType, int assetId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => !w.IsDelete && w.AssetType == assetType && w.AssetId == assetId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PagedResult<AssetPermissionType>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public async Task<SPResult<AssetPermissionTypeOutputDTOList>> GetListByParams(AssetPermissionTypeListFilterVM model, CancellationToken cancellationToken)
        {
            var result = await QueryHelper.GetQueryMultipleTwoParamAsync<AssetPermissionTypeOutputDTO, ListTotalCountVM>(_unitOfWork, "[dbo].[usp_GetAssetPermissionTypeByParams]", model);
            return new SPResult<AssetPermissionTypeOutputDTOList>
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new AssetPermissionTypeOutputDTOList
                {
                    result = result.dataT,
                    totalCount = result.dataG.totalRecords
                }
            };
        }

    }
}
