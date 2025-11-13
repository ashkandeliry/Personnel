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
    public class OrganizationLogService : Service<OrganizationLog, OrganizationLogInsertInputVM, BoolResult, OrganizationLogUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationLogOuputDTO, OrganizationLogListFilterVM, OrganizationLogOuputDTO>, IOrganizationLogService
    {
        private readonly IOrganizationLogRepository _OrganizationLogRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        public OrganizationLogService(IOrganizationLogRepository OrganizationLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper) : base(OrganizationLogRepository, mapper)
        {
            _OrganizationLogRepository = OrganizationLogRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
        }

        public async Task CreateAsync(Organization dto, CancellationToken cancellationToken)
        {
            OrganizationLog obj = dto.Adapt<OrganizationLog>();
            obj.Id = 0;
            obj.RecordId = dto.Id;
            await _OrganizationLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

