using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;

namespace PersonelManagement.Domain;

public class UserEducationService : IUserEducationService
{
    private readonly IUserEducationRepository _repository;
    private readonly IRequestInfo _requestInfo;
    private readonly IMapper _mapper;
    private readonly IRequestLanguage _requestLanguage;
    private readonly CorePagingSettings _pagingSettings;
    private readonly GetWayServiceSettings _getWayServiceSettings;
    private readonly IHttpContextAccessor _httpContextAccessor;


    public UserEducationService(IUserEducationRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage,
        IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings, IHttpContextAccessor httpContextAccessor
            )
    {
        _mapper = mapper;
        _repository = repository;
        _pagingSettings = pagingSettings.Value;
        _requestInfo = requestInfo;
        _requestLanguage = requestLanguage;
        _getWayServiceSettings = getWayServiceSettings.Value;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<BoolResult> CreateAsync(EducationVM model, CancellationToken cancellationToken)
    {
        var education = DataMapping(model, null, DataMappingMode.Create);
        var result = await _repository.AddEntityAsync(education, cancellationToken);
        return new BoolResult() { Data = true, Message = "200" };
    }

    public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, (int)id);
        if (getData == null)
            throw new Exception("4");//موردی یافت نشد
        getData.DeletedOnDate = DateTime.Now;
        getData.IsDelete = true;
        getData.DeletedByUserId = _requestInfo.UserId;
        await _repository.UpdateAsync(getData, cancellationToken);

        return new BoolResult { Data = true, Message = "200" };
    }

    public async Task<BoolResult> UpdateAsync(int id, EducationVM model, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, id);
        if (getData == null)
            throw new Exception("4");//موردی یافت نشد

        getData = DataMapping(model, getData, DataMappingMode.Update);

        await _repository.UpdateAsync(getData, cancellationToken);

        return new BoolResult { Data = true, Message = "200" };
    }
    public async Task<EducationDto> GetAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _repository.GetByParam(new EducationListVM { Id = id, pageSize = 1, pageIndex = 1 });
        EducationDto? model = result.data.result.FirstOrDefault();
        if (model == null)
            return null;

        return new EducationDto()
        {
            Id = model.Id,
            UserId = model.UserId,
            DegreeLevel = LanguageManager.FilterByLanguage(model.DegreeLevel, _requestLanguage.Language).data,
            UniversityType = model.UniversityType,
            ThesisTitle = LanguageManager.FilterByLanguage(model.ThesisTitle, _requestLanguage.Language).data,
            FromYear = model.FromYear,
            ToYear = model.ToYear,
            GPA = LanguageManager.FilterByLanguage(model.GPA, _requestLanguage.Language).data,
            Description = LanguageManager.FilterByLanguage(model.Description, _requestLanguage.Language).data,
            IsApproved = model.IsApproved,
            FieldOfStudy = LanguageManager.FilterByLanguage(model.FieldOfStudy, _requestLanguage.Language).data,
            FromYearOnly = model.FromYearOnly,
            IsActiveYet = model.IsActiveYet,
            Province = LanguageManager.FilterByLanguage(model.Province, _requestLanguage.Language).data,
            ToYearOnly = model.ToYearOnly,
            Uni = LanguageManager.FilterByLanguage(model.Uni, _requestLanguage.Language).data,

        };
    }
    public async Task<ServiceResult<EducationDtoList>> GetByParams(EducationListVM model)
    {
        int PageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
        int PageSize = model?.pageSize ?? _pagingSettings.PageSize;

        model.UserId = _requestInfo.UserId;
        var result = await _repository.GetByParam(model);
        if (result == null)
            return new ServiceResult<EducationDtoList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
        foreach (var item in result.data.result)
        {
            item.ThesisTitle = LanguageManager.FilterByLanguage(item.ThesisTitle, _requestLanguage.Language).data;
            item.DegreeLevel = LanguageManager.FilterByLanguage(item.DegreeLevel, _requestLanguage.Language).data;
            item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
            item.Uni = LanguageManager.FilterByLanguage(item.Uni, _requestLanguage.Language).data;
            item.GPA = LanguageManager.FilterByLanguage(item.GPA, _requestLanguage.Language).data;
            item.Province = LanguageManager.FilterByLanguage(item.Province, _requestLanguage.Language).data;
            item.FieldOfStudy = LanguageManager.FilterByLanguage(item.FieldOfStudy, _requestLanguage.Language).data;
            item.FromYearOnly = item.FromYear.Year;
            item.ToYearOnly = item.ToYear.Year;
        }
        return new ServiceResult<EducationDtoList>()
        {
            data = new EducationDtoList()
            {
                result = result.data.result,
                totalCount = result.data.totalCount,
            },
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
        };
    }

    private UserEducation DataMapping(EducationVM model, UserEducation? getData, DataMappingMode dataMappingMode)
    {
        if (dataMappingMode == DataMappingMode.Update && getData == null)
            throw new Exception("Entity is null in Update mode");
        //getData = model.Adapt<UserEducation>();

        if (dataMappingMode == DataMappingMode.Create)
        {
            //getData = new UserEducation();
            getData = model.Adapt<UserEducation>();
            getData.CreatedByUserId = _requestInfo.UserId;
            getData.CreatedOnDate = DateTime.Now;
            getData.LastModifiedByUserId = null;
            getData.LastModifiedOnDate = null;
            getData.FromYear = model.FromYear; getData.ToYear = model.ToYear;
            getData.UserId = _requestInfo.UserId;
            getData.UniversityType = model.UniversityType;
            getData.Province = model.Province;
            getData.EducationalInstitution = model.EducationalInstitution;
            getData.FieldOfStudy = model.FieldOfStudy;
            getData.IsActiveYet = model.IsActiveYet;
            getData.IsApproved = model.IsApproved;
            getData.DegreeLevel = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.DegreeLevel);
            getData.ThesisTitle = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.ThesisTitle);
            getData.Gpa = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.GPA);
            getData.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.Description);

        }
        else
        {
            model.Adapt(getData);
            getData.CreatedOnDate = DateTime.Now;
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.FromYear = model.FromYear;
            getData.ToYear = model.ToYear;
            getData.UserId = _requestInfo.UserId;
            getData.UniversityType = model.UniversityType;
            getData.Province = model.Province;
            getData.EducationalInstitution = model.EducationalInstitution;
            getData.FieldOfStudy = model.FieldOfStudy;
            getData.IsActiveYet = model.IsActiveYet;
            getData.IsApproved = model.IsApproved;
            getData.DegreeLevel = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.DegreeLevel, getData.DegreeLevel);
            getData.ThesisTitle = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.ThesisTitle, getData.ThesisTitle);
            getData.Gpa = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.GPA, getData.Gpa);
            getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Description, getData.Description);
        }

        return getData;
    }

    public Task<BoolResult> DeleteAllIndicesAsync()
    {
        throw new NotImplementedException();
    }
}