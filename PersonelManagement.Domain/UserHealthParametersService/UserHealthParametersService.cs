using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;



namespace PersonelManagement.Domain
{
    public class UserHealthParametersService : IUserHealthParametersService
    {
        private readonly IUserHealthParametersRepository _userHealthParametersRepository;
        private readonly IHealthParametersRepository _healthParametersRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IDocumentService _documentService;
                
        public UserHealthParametersService(IUserHealthParametersRepository userHealthParametersRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage,
            IDocumentService documentService,IOrganizationRepository organizationRepository, IHealthParametersRepository healthParametersRepository)
        {
            _userHealthParametersRepository = userHealthParametersRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _organizationRepository = organizationRepository;
            _documentService = documentService;
            _healthParametersRepository = healthParametersRepository;
        }

        public async Task<BoolResult> CreateAsync(UserHealthParametersInsertInputvm dto, CancellationToken cancellationToken)
        {
            UserHealthParameter obj = dto.Adapt<UserHealthParameter>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, obj.Description);
            obj.ParameterValue = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, obj.ParameterValue);
            var checkParamIsparrent = await _healthParametersRepository.GetByIdAsync(cancellationToken, dto.HealthParamId);
            if (checkParamIsparrent == null)
                throw new Exception("health param not found");
            if (checkParamIsparrent.ParrentId == null)
                throw new Exception("this param is parrent (declare a child param for this param)");

            var checkparam = await _userHealthParametersRepository.GetByParamId(dto.HealthParamId, cancellationToken);
            if (checkparam != null)
            {
                throw new Exception("data with parameter id seved already.");
            }
            var result = await _userHealthParametersRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _userHealthParametersRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;

            await _userHealthParametersRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<List<UserHealthParametersVM>> ListAsync(UserHealthParametersFilter dto, CancellationToken cancellationToken)
        {
            var getData = await _userHealthParametersRepository.List(dto, cancellationToken);
            if (getData.Count <= 0)
                return null;

            HeathParametersFilterVM healthParams = new HeathParametersFilterVM
            {
                OrganizationId = _requestInfo.OrganizationId
            };

            var savedParams = await _healthParametersRepository.GetByids(getData.Select(s => s.HealthParamId).ToList(), cancellationToken);

            var parrentParams = savedParams.Where(w => w.ParrentId != null).Select(s => s.ParrentId.Value).Distinct().ToList();

            var mainParams = await _healthParametersRepository.GetByids(parrentParams, cancellationToken);

            List<UserHealthParametersVM> result = new List<UserHealthParametersVM>();
            foreach (var item in mainParams)
            {
                UserHealthParametersVM data = new UserHealthParametersVM();
                data.Detaile = new List<UserHealthParametersDetail>();

                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;

                    var detailes = savedParams.Where(w => w.ParrentId == item.Id);
                    foreach (var dtl in detailes)
                    {
                        var findItem = getData.Where(w => w.HealthParamId == dtl.Id).FirstOrDefault();
                        if (findItem != null)
                        {
                            AttachmentVM Attachment = new AttachmentVM();
                            if (findItem.FileId != null)
                            {
                                Attachment = await _documentService.GetFileAsync(findItem.FileId.Value, cancellationToken);
                            }
                            var paramDetaile = findItem.Adapt<UserHealthParametersDetail>();
                            paramDetaile.ParameterTitle=LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                            paramDetaile.Description = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                            paramDetaile.Attachments = Attachment;
                            data.Detaile.Add(paramDetaile);
                        }
                    }
                    result.Add(data);
                }
            }
            return result;

        }

        public async Task<BoolResult> UpdateAsync(int id, UserHealthParametersUpdateInputvm dto, CancellationToken cancellationToken)
        {
            var getData = await _userHealthParametersRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            await _userHealthParametersRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<UserHealthParametersDetail> GetAsync(int id, CancellationToken cancellationToken)
        {
            UserHealthParameter userHealthParameter = null;
            HealthParameter healthParameter = null;
            var getData = await _userHealthParametersRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.HealthParam);


            if (getData == null || getData.DeletedOnDate != null)
            {
                return null;
            }
            var fiterData = LanguageManager.FilterByLanguage(getData.HealthParam.Title, _requestLanguage.Language);
            if (fiterData == null)
            {
                return null;
            }
            AttachmentVM Attachment = new AttachmentVM();
            if (getData.FileId != null)
                Attachment = await _documentService.GetFileAsync(getData.FileId.Value, cancellationToken);
              userHealthParameter= await _userHealthParametersRepository.GetParentNamebyHealthId(getData.HealthParamId, cancellationToken);
           // if (userHealthParameter.HealthParam.ParrentId > 0)
         //   userHealthParameter = await _healthParametersRepository.GetByParentId(healthParameter.ParrentId, cancellationToken);
            var res = getData.Adapt<UserHealthParametersDetail>();

            res.ParameterTitle = LanguageManager.FilterByLanguage(getData.HealthParam?.Title, _requestLanguage.Language)?.data;
            res.ParameterValue = LanguageManager.FilterByLanguage(getData?.ParameterValue, _requestLanguage.Language)?.data;
            res.ParentParameterTitle= LanguageManager.FilterByLanguage(userHealthParameter?.HealthParam?.Title, _requestLanguage.Language)?.data ?? "";
            res.Description= LanguageManager.FilterByLanguage(userHealthParameter?.Description, _requestLanguage.Language)?.data ?? "";
            res.Attachments = Attachment;
            return res;
        }
        public async Task<ServiceResult<UserHealthParametersDetailList>> GetByParams(UserHealthParametersFilter model)
        {
            var mappingModel = model.Adapt<UserHealthParametersFilter>();
            mappingModel.UserId=_requestInfo.UserId;
            var result = await _userHealthParametersRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<UserHealthParametersDetailList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.ParameterTitle = LanguageManager.FilterByLanguage(item.ParameterTitle, _requestLanguage.Language).data;
                item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                item.ParameterValue = LanguageManager.FilterByLanguage(item.ParameterValue, _requestLanguage.Language).data;
                item.ParentParameterTitle = LanguageManager.FilterByLanguage(item.ParentParameterTitle, _requestLanguage.Language).data;
                AttachmentVM Attachment = new AttachmentVM();
                if (item.FileId != null)
                {
                    Attachment = await _documentService.GetFileAsync(item.FileId, CancellationToken.None);
                }
                item.Attachments = Attachment;
            }
            return new ServiceResult<UserHealthParametersDetailList>()
            {
                data = new UserHealthParametersDetailList()
                {
                    result = result.data.result,

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
    }
}

