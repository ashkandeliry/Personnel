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
using GetWay.Share.Model.Enums;

namespace PersonelManagement.Domain
{
	public class UserJobLogService : Service<UserJobsLog, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobOuputDTO>, IUserJobLogService
    {
		private readonly IUsersJobLogRepository _repository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserJobLogService(IUsersJobLogRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(repository, mapper)
		{
            _repository = repository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserJob dto, CancellationToken cancellationToken)
        {
            UserJobsLog obj = dto.Adapt<UserJobsLog>();
            obj.RecordId = dto.Id;
            obj.RecordStatus=(byte)RecordStatus.On;
            obj.Id = 0;
            await _repository.AddAsync(obj, cancellationToken);
        }
    }
}

