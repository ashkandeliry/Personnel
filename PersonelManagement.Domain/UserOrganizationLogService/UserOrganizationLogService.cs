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
	public class UserOrganizationLogService : Service<UserOrganizationLog,UserOrganizationLogInsertInputVM,BoolResult,UserOrganizationLogUpdateInputVM,BoolResult,object,BoolResult,object,UserOrganizationLogOuputDTO,UserOrganizationLogListFilterVM,UserOrganizationLogOuputDTO>,IUserOrganizationLogService
	{
		private readonly IUserOrganizationLogRepository _UserOrganizationLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserOrganizationLogService(IUserOrganizationLogRepository UserOrganizationLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UserOrganizationLogRepository, mapper)
		{
			_UserOrganizationLogRepository = UserOrganizationLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserOrganization dto, CancellationToken cancellationToken)
        {
            UserOrganizationLog obj = dto.Adapt<UserOrganizationLog>();
            obj.RecordId = dto.UserId;
            await _UserOrganizationLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

