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
	public class AssetRoleLogService : Service<AssetRoleLog,AssetRoleLogInsertInputVM,BoolResult,AssetRoleLogUpdateInputVM,BoolResult,object,BoolResult,object,AssetRoleLogOuputDTO,AssetRoleLogListFilterVM,AssetRoleLogOuputDTO>,IAssetRoleLogService
	{
		private readonly IAssetRoleLogRepository _AssetRoleLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public AssetRoleLogService(IAssetRoleLogRepository AssetRoleLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(AssetRoleLogRepository, mapper)
		{
			_AssetRoleLogRepository = AssetRoleLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(AssetRole dto, CancellationToken cancellationToken)
        {
            AssetRoleLog obj = dto.Adapt<AssetRoleLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _AssetRoleLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

