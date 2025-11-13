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
    public class SkillLogService : Service<SkillLog, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>, ISkillLogService
    {
        private readonly ISkillLogRepository _UsersLogRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        public SkillLogService(ISkillLogRepository UsersLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper) : base(UsersLogRepository, mapper)
        {
            _UsersLogRepository = UsersLogRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
        }

        public async Task CreateAsync(Skill dto, CancellationToken cancellationToken)
        {
            SkillLog obj = dto.Adapt<SkillLog>();
            obj.RecordId = dto.Id;
            await _UsersLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

