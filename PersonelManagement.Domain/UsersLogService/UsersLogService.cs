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
	public class UsersLogService : Service<UsersLog,UsersLogInsertInputVM,BoolResult,UsersLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersLogOuputDTO,UsersLogListFilterVM,UsersLogOuputDTO>,IUsersLogService
	{
		private readonly IUsersLogRepository _UsersLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UsersLogService(IUsersLogRepository UsersLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UsersLogRepository, mapper)
		{
			_UsersLogRepository = UsersLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(User dto, CancellationToken cancellationToken)
        {
            UsersLog obj = dto.Adapt<UsersLog>();
            obj.RecordId = dto.UserId;
            await _UsersLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

