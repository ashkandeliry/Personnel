using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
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

public class UserContractService : IUserContractService
{
    private readonly IUserContractRepository _repository;
    private readonly IRequestInfo _requestInfo;
    private readonly IMapper _mapper;
    private readonly IRequestLanguage _requestLanguage;
    private readonly CorePagingSettings _pagingSettings;
    public UserContractService(IUserContractRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage)
    {
        _mapper = mapper;
        _repository = repository;
        _pagingSettings = pagingSettings.Value;
        _requestInfo = requestInfo;
        _requestLanguage = requestLanguage;
    }

    public async Task<PagedResult<UsersContractOuputDTO>> ListAsync(UsersContractListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
    {
        var PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
        var PageSize = pageSize ?? _pagingSettings.PageSize;
        var data = await _repository.List(PageIndex, PageSize, _requestInfo.UserId, cancellationToken);
        PagedResult<UsersContractOuputDTO> PagedData = new PagedResult<UsersContractOuputDTO>
        {
            CurrentPage = data.CurrentPage,
            PageCount = data.PageCount,
            PageSize = data.PageSize,
            RowCount = data.RowCount,
            TotalCount = data.TotalCount
        };

        foreach (var item in data.Results)
        {
            var filterData = LanguageManager.FilterByLanguage(item.User.FirstName, _requestLanguage.Language);
            if (filterData != null)
            {
                var res = item.Adapt<UsersContractOuputDTO>();
                res.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                res.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                res.User = new User_On_UsersContractOuputDTO
                {
                    FirstName = LanguageManager.FilterByLanguage(item.User.FirstName, _requestLanguage.Language).data,
                    LastName = LanguageManager.FilterByLanguage(item.User.LastName, _requestLanguage.Language).data,
                };
                PagedData.Results.Add(res);
            }
        }
        return PagedData;
    }

}