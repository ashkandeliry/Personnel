using GetWay.Share.Model.Personel.Core.Model;
using GetWay.Share.Model.Personel.Core.Model.EducationVM;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Transactions;

namespace PersonelManagement.Domain;

public class UserEducationLogService :
    Service<UserEducationLog, object, BoolResult, object, BoolResult, object, BoolResult, object, object, object, object>, IUserEducationLogService
{
    private readonly IUserEducationLogRepository _userEducationLogRepository;
    private readonly CorePagingSettings _pagingSettings;
    private readonly IMapper _mapper;
    public UserEducationLogService(IUserEducationLogRepository userEducationLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper) : base(userEducationLogRepository, mapper)
    {
        _userEducationLogRepository = userEducationLogRepository;
        _pagingSettings = pagingSettings.Value;
        _mapper = mapper;
    }


    public async Task CreateAsync(UserEducation dto, CancellationToken cancellationToken)
    {
        UserEducationLog obj = dto.Adapt<UserEducationLog>();
        obj.RecordId = dto.Id;
        await _userEducationLogRepository.AddAsync(obj, cancellationToken);
    }
}