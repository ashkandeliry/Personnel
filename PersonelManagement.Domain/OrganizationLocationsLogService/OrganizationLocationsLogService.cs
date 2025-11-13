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
	public class OrganizationLocationsLogService : Service<OrganizationLocationsLog,OrganizationLocationsLogInsertInputVM,BoolResult,OrganizationLocationsLogUpdateInputVM,BoolResult,object,BoolResult,object,OrganizationLocationsLogOuputDTO,OrganizationLocationsLogListFilterVM,OrganizationLocationsLogOuputDTO>,IOrganizationLocationsLogService
	{
		private readonly IOrganizationLocationsLogRepository _OrganizationLocationsLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public OrganizationLocationsLogService(IOrganizationLocationsLogRepository OrganizationLocationsLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(OrganizationLocationsLogRepository, mapper)
		{
			_OrganizationLocationsLogRepository = OrganizationLocationsLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(OrganizationLocation dto, CancellationToken cancellationToken)
        {
            OrganizationLocationsLog obj = dto.Adapt<OrganizationLocationsLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _OrganizationLocationsLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

