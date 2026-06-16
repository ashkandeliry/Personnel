using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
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
    public class UserSkillService : IUserSkillService
    {
        private readonly IUserSkillRepository _userSkillRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly ISkillService _SkillService;
        private readonly IDocumentService _DocumentService;
        private readonly IElasticService _elasticService;
        private readonly IGenericElasticService<ElasticUserSkill> _elasticSearch;

        public UserSkillService(IUserSkillRepository userSkillRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IGenericElasticService<ElasticUserSkill> elasticSearch,
        IRequestInfo requestInfo, IRequestLanguage requestLanguage,
            ISkillService skillService, IDocumentService dcumentService, IElasticService elasticService)
        {
            _userSkillRepository = userSkillRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _SkillService = skillService;
            _DocumentService = dcumentService;
            _elasticSearch = elasticSearch;
            _elasticService = elasticService;
        }



        public async Task<BoolResult> CreateAsync(CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            UserSkill obj = DataMapping(dto, null, DataMappingMode.Create);

            var result = await _userSkillRepository.AddEntityAsync(obj, cancellationToken);

            //await new UserSkillElasticsHelper(_elasticSearch, _requestLanguage, _SkillService, _userSkillRepository).ElasticIndexer(result, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userSkillRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _userSkillRepository.UpdateAsync(getData, cancellationToken);
            //await _elasticSearch.DeleteAsync(getData.Id.ToString());
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<UserSkillDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var model = new UserSkillListFilterVm
            {
                Id = id,
            };

            var result = await _userSkillRepository.GetByParams(model);

            var item = result?.data.result.FirstOrDefault();
            if (item == null)
                return null;

            var res = item.Adapt<UserSkillDTO>();
            res.Title = LanguageManager
         .FilterByLanguage(res.Title, _requestLanguage.Language).data;

            res.CategoryTitle = !string.IsNullOrEmpty(res.CategoryTitle)
                ? LanguageManager.FilterByLanguage(res.CategoryTitle, _requestLanguage.Language).data
                : null;
            AttachmentVM Attachment = new AttachmentVM();
            if (item.FileId != null)
                Attachment = await _DocumentService.GetFileAsync(item.FileId.Value, CancellationToken.None);
            res.attachment = Attachment;

            return res;
        }

        public async Task<ServiceResult<UserSkillDTOList>> GetByParams(UserSkillListFilterVm model)
        {

            int PageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = model?.pageSize ?? _pagingSettings.PageSize;
            model.pageSize = PageSize;
            model.pageIndex = PageIndex;


            //var esRes = await new UserSkillElasticsHelper(_elasticSearch, _requestLanguage, _SkillService, _userSkillRepository).ElasticFilter(model, PageIndex, PageSize);

            //if (esRes.isSuccessful && esRes.Data.Any())
            //{
            //    var data = esRes.Data.Adapt<List<UserSkillDTO>>();
            //    foreach (var item in data)
            //    {
            //        item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language)?.data;

            //        item.CategoryTitle = LanguageManager.FilterByLanguage(item.CategoryTitle, _requestLanguage.Language)?.data;

            //        AttachmentVM Attachment = new AttachmentVM();
            //        if (item.FileId != null)
            //            Attachment = await _DocumentService.GetFileAsync(item.FileId.Value, CancellationToken.None);
            //        item.attachment = new AttachmentVM();
            //        item.attachment = Attachment;
            //    }
            //    return new ServiceResult<UserSkillDTOList>
            //    {
            //        isSuccessful = true,
            //        data = new UserSkillDTOList
            //        {
            //            result = data,
            //            totalCount = esRes.TotalCount
            //        }
            //    };
            //}

            model.UserId = _requestInfo.UserId;
            var result = await _userSkillRepository.GetByParams(model);
            if (result == null)
                return new ServiceResult<UserSkillDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            foreach (var item in result.data.result)
            {
                item.Title =
                    LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language)?.data;

                item.CategoryTitle =
                    LanguageManager.FilterByLanguage(item.CategoryTitle, _requestLanguage.Language)?.data;
                AttachmentVM Attachment = new AttachmentVM();
                if (item.FileId != null)
                    Attachment = await _DocumentService.GetFileAsync(item.FileId.Value, CancellationToken.None);
                item.attachment = Attachment;
            }

            return new ServiceResult<UserSkillDTOList>()
            {
                data = new UserSkillDTOList()
                {
                    result = result.data.result,

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
        public async Task<BoolResult> UpdateAsync(long id, CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var getData = await _userSkillRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData = DataMapping(dto, getData, DataMappingMode.Update);

            await _userSkillRepository.UpdateAsync(getData, cancellationToken);

            //await new UserSkillElasticsHelper(_elasticSearch, _requestLanguage, _SkillService, _userSkillRepository).ElasticIndexer(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
        //=> await new UserSkillElasticsHelper(_elasticSearch, _requestLanguage, _SkillService, _userSkillRepository).Reindex(cancellationToken);

        public async Task<BoolResult> IndexRemove()
        {
            throw new NotImplementedException();
        }
        //=> await new UserSkillElasticsHelper(_elasticSearch, _requestLanguage, _SkillService, _userSkillRepository).IndexRemove();


        private UserSkill DataMapping(CreateUserSkillRequestDto model, UserSkill? getData, DataMappingMode dataMappingMode)
        {
            if (dataMappingMode == DataMappingMode.Create)
            {
                getData = model.Adapt<UserSkill>();
                getData.CreatedByUserId = _requestInfo.UserId;
                getData.CreatedOnDate = DateTime.Now;
                getData.LastModifiedByUserId = null;
                getData.LastModifiedOnDate = null;
            }
            else
            {
                model.Adapt(getData);
                getData.LastModifiedByUserId = _requestInfo.UserId;
                getData.LastModifiedOnDate = DateTime.Now;
            }

            return getData;
        }


        public Task<BoolResult> DeleteAllIndicesAsync()
        {
            throw new NotImplementedException();
        }
    }
}

