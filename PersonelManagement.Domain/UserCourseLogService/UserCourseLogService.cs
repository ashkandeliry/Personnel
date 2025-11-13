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
    public class UserCourseLogService : Service<UserCourseLog, UsersCourseInsertInputVM, BoolResult, UsersCourseUpdateInputVM, BoolResult, object, BoolResult, object, UserCourseOuputDTO, UsersCourseListFilterVM, UserCourseListOuputDTO>, IUserCourseLogService
    {
        private readonly IUsersCourseLogRepository _repository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        public UserCourseLogService(IUsersCourseLogRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
        }

        public async Task CreateAsync(UserCourse model, CancellationToken cancellationToken)
        {
            UserCourseLog obj = model.Adapt<UserCourseLog>();
            obj.RecordId = model.Id;
            await _repository.AddAsync(obj, cancellationToken);
        }
    }
}

