using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using MapsterMapper;
using Microsoft.Extensions.Options;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class PendingUserService : Service<PendingUser, PendingUser, BoolResult, PendingUser, BoolResult, object, BoolResult, object, PendingUser, PendingUser, PendingUser>, IPendingUserSevice
    {
        private readonly IPendingUserRepository _pendingUserRepository;

        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        public PendingUserService(IPendingUserRepository pendingUserRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(pendingUserRepository, mapper)
        {
            _pendingUserRepository = pendingUserRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<PendingUser?> GetByUserName(string username, CancellationToken cancellationToken)
        {
            return await _pendingUserRepository.GetByUsernameAsync(username, cancellationToken);
        }
    }

}

