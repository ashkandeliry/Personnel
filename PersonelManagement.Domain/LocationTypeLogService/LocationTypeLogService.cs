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
	public class LocationTypeLogService : Service<LocationTypeLog,LocationTypeLogInsertInputVM,BoolResult,LocationTypeLogUpdateInputVM,BoolResult,object,BoolResult,object,LocationTypeLogOuputDTO,LocationTypeLogListFilterVM,LocationTypeLogOuputDTO>,ILocationTypeLogService
	{
		private readonly ILocationTypeLogRepository _LocationTypeLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public LocationTypeLogService(ILocationTypeLogRepository LocationTypeLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(LocationTypeLogRepository, mapper)
		{
			_LocationTypeLogRepository = LocationTypeLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(LocationType dto, CancellationToken cancellationToken)
        {
            LocationTypeLog obj = dto.Adapt<LocationTypeLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _LocationTypeLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

