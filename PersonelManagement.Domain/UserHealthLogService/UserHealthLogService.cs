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
	public class UserHealthLogService : Service<UserHealthRecordLog, UsersHealthInsertInputVM, BoolResult, UsersHealthUpdateInputVM, BoolResult, object, BoolResult, object, UsersHealthOuputDTO, UsersHealthListFilterVM, UsersHealthOuputDTO>, IUserHealthLogService
    {
		private readonly IUsersHealthLogRepository _repository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserHealthLogService(IUsersHealthLogRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(repository, mapper)
		{
            _repository = repository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserHealthRecord dto, CancellationToken cancellationToken)
        {
            UserHealthRecordLog obj = dto.Adapt<UserHealthRecordLog>();
            obj.RecordId = dto.Id;
			try
			{
            await _repository.AddAsync(obj, cancellationToken);

			}
			catch (Exception ex)
			{

				throw;
			}
        }
    }
}

