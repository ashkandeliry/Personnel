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
	public class UsersLocationsLogService : Service<UsersLocationsLog,UsersLocationsLogInsertInputVM,BoolResult,UsersLocationsLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersLocationsLogOuputDTO,UsersLocationsLogListFilterVM,UsersLocationsLogOuputDTO>,IUsersLocationsLogService
	{
		private readonly IUsersLocationsLogRepository _UsersLocationsLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UsersLocationsLogService(IUsersLocationsLogRepository UsersLocationsLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UsersLocationsLogRepository, mapper)
		{
			_UsersLocationsLogRepository = UsersLocationsLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UsersLocation dto, CancellationToken cancellationToken)
        {
            UsersLocationsLog obj = dto.Adapt<UsersLocationsLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _UsersLocationsLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

