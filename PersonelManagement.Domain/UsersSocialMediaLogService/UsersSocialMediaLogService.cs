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
	public class UsersSocialMediaLogService : Service<UsersSocialMediaLog,UsersSocialMediaLogInsertInputVM,BoolResult,UsersSocialMediaLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersSocialMediaLogOuputDTO,UsersSocialMediaLogListFilterVM,UsersSocialMediaLogOuputDTO>,IUsersSocialMediaLogService
	{
		private readonly IUsersSocialMediaLogRepository _UsersSocialMediaLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UsersSocialMediaLogService(IUsersSocialMediaLogRepository UsersSocialMediaLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UsersSocialMediaLogRepository, mapper)
		{
			_UsersSocialMediaLogRepository = UsersSocialMediaLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UsersSocialMedium dto, CancellationToken cancellationToken)
        {
            UsersSocialMediaLog obj = dto.Adapt<UsersSocialMediaLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _UsersSocialMediaLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

