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
	public class UserDetailLogService : Service<UserDetailLog,UserDetailLogInsertInputVM,BoolResult,UserDetailLogUpdateInputVM,BoolResult,object,BoolResult,object,UserDetailLogOuputDTO,UserDetailLogListFilterVM,UserDetailLogOuputDTO>,IUserDetailLogService
	{
		private readonly IUserDetailLogRepository _UserDetailLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserDetailLogService(IUserDetailLogRepository UserDetailLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UserDetailLogRepository, mapper)
		{
			_UserDetailLogRepository = UserDetailLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserDetail dto, CancellationToken cancellationToken)
        {
            UserDetailLog obj = dto.Adapt<UserDetailLog>();
            obj.RecordId = dto.UserId;
            await _UserDetailLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

