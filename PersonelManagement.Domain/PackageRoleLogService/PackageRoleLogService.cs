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
	public class PackageRoleLogService : Service<PackageRoleLog,PackageRoleLogInsertInputVM,BoolResult,PackageRoleLogUpdateInputVM,BoolResult,object,BoolResult,object,PackageRoleLogOuputDTO,PackageRoleLogListFilterVM,PackageRoleLogOuputDTO>,IPackageRoleLogService
	{
		private readonly IPackageRoleLogRepository _PackageRoleLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public PackageRoleLogService(IPackageRoleLogRepository PackageRoleLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(PackageRoleLogRepository, mapper)
		{
			_PackageRoleLogRepository = PackageRoleLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(PackageRole dto, CancellationToken cancellationToken)
        {
            PackageRoleLog obj = dto.Adapt<PackageRoleLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _PackageRoleLogRepository.AddAsync(obj, cancellationToken);
        }


    }
}

