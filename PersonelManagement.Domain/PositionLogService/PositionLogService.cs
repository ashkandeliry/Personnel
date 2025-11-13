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
	public class PositionLogService : Service<PositionLog,PositionLogInsertInputVM,BoolResult,PositionLogUpdateInputVM,BoolResult,object,BoolResult,object,PositionLogOuputDTO,PositionLogListFilterVM,PositionLogOuputDTO>,IPositionLogService
	{
		private readonly IPositionLogRepository _PositionLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public PositionLogService(IPositionLogRepository PositionLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(PositionLogRepository, mapper)
		{
			_PositionLogRepository = PositionLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(Position dto, CancellationToken cancellationToken)
        {
            PositionLog obj = dto.Adapt<PositionLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _PositionLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

