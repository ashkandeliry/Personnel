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
	public class SocialMediaLogService : Service<SocialMediaLog,SocialMediaLogInsertInputVM,BoolResult,SocialMediaLogUpdateInputVM,BoolResult,object,BoolResult,object,SocialMediaLogOuputDTO,SocialMediaLogListFilterVM,SocialMediaLogOuputDTO>,ISocialMediaLogService
	{
		private readonly ISocialMediaLogRepository _SocialMediaLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public SocialMediaLogService(ISocialMediaLogRepository SocialMediaLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(SocialMediaLogRepository, mapper)
		{
			_SocialMediaLogRepository = SocialMediaLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}
        public async Task CreateAsync(SocialMedium dto, CancellationToken cancellationToken)
        {
            SocialMediaLog obj = dto.Adapt<SocialMediaLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _SocialMediaLogRepository.AddAsync(obj, cancellationToken);
        }
    }
}

