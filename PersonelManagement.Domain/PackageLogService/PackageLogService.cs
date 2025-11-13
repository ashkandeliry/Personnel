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
	public class PackageLogService : Service<PackageLog,PackageLogInsertInputVM,BoolResult,PackageLogUpdateInputVM,BoolResult,object,BoolResult,object,PackageLogOuputDTO,PackageLogListFilterVM,PackageLogOuputDTO>,IPackageLogService
	{
		private readonly IPackageLogRepository _PackageLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public PackageLogService(IPackageLogRepository PackageLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(PackageLogRepository, mapper)
		{
			_PackageLogRepository = PackageLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(Package dto, CancellationToken cancellationToken)
        {
            PackageLog obj = dto.Adapt<PackageLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _PackageLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

