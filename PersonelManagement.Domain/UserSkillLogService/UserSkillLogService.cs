using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
namespace PersonelManagement.Domain
{
    public class UserSkillLogService : Service<UserSkillLog, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult, object, BoolResult, object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>, IUserSkillLogService
    {
		private readonly IUserSkillLogRepository _UsersLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public UserSkillLogService(IUserSkillLogRepository UsersLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(UsersLogRepository, mapper)
		{
			_UsersLogRepository = UsersLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(UserSkill dto, CancellationToken cancellationToken)
        {
            UserSkillLog obj = dto.Adapt<UserSkillLog>();
            obj.RecordId = dto.Id;
            await _UsersLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

