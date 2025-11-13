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
	public class UserRelationsLogService : Service<UserRelationsLog,UserRelationsLogInsertInputVM,BoolResult,UserRelationsLogUpdateInputVM,BoolResult,object,BoolResult,object,UserRelationsLogOuputDTO,UserRelationsLogListFilterVM,UserRelationsLogOuputDTO>,IUserRelationsLogService
	{
		private readonly IUserRelationsLogRepository _UserRelationsLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserRelationsLogService(IUserRelationsLogRepository UserRelationsLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UserRelationsLogRepository, mapper)
		{
			_UserRelationsLogRepository = UserRelationsLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserRelation dto, CancellationToken cancellationToken)
        {
            UserRelationsLog obj = dto.Adapt<UserRelationsLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _UserRelationsLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

