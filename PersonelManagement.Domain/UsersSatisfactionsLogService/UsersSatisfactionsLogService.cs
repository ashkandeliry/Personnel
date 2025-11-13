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
	public class UsersSatisfactionsLogService : Service<UsersSatisfactionsLog,UsersSatisfactionsLogInsertInputVM,BoolResult,UsersSatisfactionsLogUpdateInputVM,BoolResult,object,BoolResult,object,UsersSatisfactionsLogOuputDTO,UsersSatisfactionsLogListFilterVM,UsersSatisfactionsLogOuputDTO>,IUsersSatisfactionsLogService
	{
		private readonly IUsersSatisfactionsLogRepository _UsersSatisfactionsLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UsersSatisfactionsLogService(IUsersSatisfactionsLogRepository UsersSatisfactionsLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UsersSatisfactionsLogRepository, mapper)
		{
			_UsersSatisfactionsLogRepository = UsersSatisfactionsLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UsersSatisfaction dto, CancellationToken cancellationToken)
        {
            UsersSatisfactionsLog obj = dto.Adapt<UsersSatisfactionsLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _UsersSatisfactionsLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

