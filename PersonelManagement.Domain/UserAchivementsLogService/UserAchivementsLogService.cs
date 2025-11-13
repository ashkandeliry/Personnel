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
	public class UserAchivementsLogService : Service<UserAchivementLog, object, BoolResult, object, BoolResult, object, BoolResult, object, object, object, object>, IUserAchivementsLogService
    {
		private readonly IUserAchivementsLogRepository _repository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserAchivementsLogService(IUserAchivementsLogRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(repository, mapper)
		{
            _repository = repository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserAchivement dto, CancellationToken cancellationToken)
        {
            UserAchivementLog obj = dto.Adapt<UserAchivementLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _repository.AddAsync(obj, cancellationToken);
        }

    }
}

