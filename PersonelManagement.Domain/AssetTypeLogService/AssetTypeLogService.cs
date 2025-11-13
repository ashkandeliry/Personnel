using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Microsoft.Extensions.Options;
using HRBoxLibrary.Helper.Extensions;
using Service.Domain;
using MapsterMapper;
using PersonelManagement.Core.Service;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Mapster;

namespace PersonelManagement.Domain
{
	public class AssetTypeLogService : Service<AssetTypeLog,AssetTypeLogInsertInputVM,BoolResult,AssetTypeLogUpdateInputVM,BoolResult,object,BoolResult,object,AssetTypeLogOuputDTO,AssetTypeLogListFilterVM,AssetTypeLogOuputDTO>,IAssetTypeLogService
	{
		private readonly IAssetTypeLogRepository _AssetTypeLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public AssetTypeLogService(IAssetTypeLogRepository AssetTypeLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(AssetTypeLogRepository, mapper)
		{
			_AssetTypeLogRepository = AssetTypeLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(AssetType dto, CancellationToken cancellationToken)
        {
            AssetTypeLog obj = dto.Adapt<AssetTypeLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _AssetTypeLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

