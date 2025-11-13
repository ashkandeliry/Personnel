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
	public class PermissionRoleLogService : Service<RoleLog,PermissionRoleLogInsertInputVM,BoolResult,PermissionRoleLogUpdateInputVM,BoolResult,object,BoolResult,object,PermissionRoleLogOuputDTO,PermissionRoleLogListFilterVM,PermissionRoleLogOuputDTO>,IPermissionRoleLogService
	{
		private readonly IPermissionRoleLogRepository _PermissionRoleLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public PermissionRoleLogService(IPermissionRoleLogRepository PermissionRoleLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(PermissionRoleLogRepository, mapper)
		{
			_PermissionRoleLogRepository = PermissionRoleLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}
        public async Task CreateAsync(Role dto, CancellationToken cancellationToken)
        {
            RoleLog obj = dto.Adapt<RoleLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _PermissionRoleLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

