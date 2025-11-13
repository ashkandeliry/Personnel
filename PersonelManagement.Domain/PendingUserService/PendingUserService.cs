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
using HRBoxLibrary.Helper;
using MultiLanguage.Helper;
using HRBoxLibrary.Helper.Enum;
using GetWay.Share.Model.Enums;
using System.Transactions;
using GetWay.Share.Model;
using static HRBoxLibrary.Helper.Utilities.ResultModel;
using Mapster;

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
            IMapper mapper, IRequestInfo requestInfo, IPackageLogService packageLogService, IRequestLanguage requestLanguage) : base(pendingUserRepository, mapper)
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

