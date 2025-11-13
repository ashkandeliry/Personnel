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
	public class UserAccessLevelsLogService : Service<UserAccessLevelsLog,UserAccessLevelsLogInsertInputVM,BoolResult,UserAccessLevelsLogUpdateInputVM,BoolResult,object,BoolResult,object,UserAccessLevelsLogOuputDTO,UserAccessLevelsLogListFilterVM,UserAccessLevelsLogOuputDTO>,IUserAccessLevelsLogService
	{
		private readonly IUserAccessLevelsLogRepository _UserAccessLevelsLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserAccessLevelsLogService(IUserAccessLevelsLogRepository UserAccessLevelsLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UserAccessLevelsLogRepository, mapper)
		{
			_UserAccessLevelsLogRepository = UserAccessLevelsLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserAccessLevel dto, CancellationToken cancellationToken)
        {
            UserAccessLevelsLog obj = dto.Adapt<UserAccessLevelsLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _UserAccessLevelsLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

