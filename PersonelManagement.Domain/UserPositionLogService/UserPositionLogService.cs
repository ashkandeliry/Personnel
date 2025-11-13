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
	public class UserPositionLogService : Service<UserPositionLog,UserPositionLogInsertInputVM,BoolResult,UserPositionLogUpdateInputVM,BoolResult,object,BoolResult,object,UserPositionLogOuputDTO,UserPositionLogListFilterVM,UserPositionLogOuputDTO>,IUserPositionLogService
	{
		private readonly IUserPositionLogRepository _UserPositionLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserPositionLogService(IUserPositionLogRepository UserPositionLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UserPositionLogRepository, mapper)
		{
			_UserPositionLogRepository = UserPositionLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserPosition dto, CancellationToken cancellationToken)
        {
            UserPositionLog obj = dto.Adapt<UserPositionLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _UserPositionLogRepository.AddAsync(obj, cancellationToken);
        }
    }
}

