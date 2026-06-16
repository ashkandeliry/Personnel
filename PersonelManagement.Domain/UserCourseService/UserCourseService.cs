using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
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
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using System.Transactions;
namespace PersonelManagement.Domain
{
    public class UserCourseService : IUserCourseService
    {
        private readonly IUsersCourseRepository _UserCourseRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDocumentService _documentService;
        private readonly GetWayServiceSettings _getWayServiceSettings;


        public UserCourseService(IUsersCourseRepository UserCourseRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage,
            IHttpContextAccessor httpContextAccessor, IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings, IDocumentService documentService
            ) 
        {
            _UserCourseRepository = UserCourseRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _httpContextAccessor = httpContextAccessor;
            _getWayServiceSettings = getWayServiceSettings.Value;
            _documentService = documentService;
        }

        public async Task<BoolResult> CreateAsync(UsersCourseInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserCourse objUser = dto.Adapt<UserCourse>();
            objUser.CreatedByUserId = _requestInfo.UserId;
            objUser.LastModifiedByUserId = _requestInfo.UserId;
            objUser.CreatedOnDate = DateTime.Now;
            objUser.LastModifiedOnDate = DateTime.Now;
            objUser.IsDelete = false;
            objUser.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
            objUser.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
            objUser.Type = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Type);
            objUser.CenterName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.CenterName);

            UserCourse result;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                result = await _UserCourseRepository.AddEntityAsync(objUser, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _UserCourseRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("173");//کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد


            await _UserCourseRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UsersCourseOuputDTO> GetAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _UserCourseRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData == null)
                {
                    return null;
                }
                AttachmentVM Attachment = new AttachmentVM();
                if (getData.FileId != null)
                {
                    Attachment = await _documentService.GetFileAsync(getData.FileId.Value, cancellationToken);
                }

                var res = getData.Adapt<UsersCourseOuputDTO>();
                res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
                res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                res.Type = LanguageManager.FilterByLanguage(getData.Type, _requestLanguage.Language).data;
                res.Level = LanguageManager.FilterByLanguage(getData.Level, _requestLanguage.Language).data;
                res.CenterName = LanguageManager.FilterByLanguage(getData.CenterName, _requestLanguage.Language).data;
                res.Attachments = new AttachmentVM();
                res.Attachments = Attachment;
                return res;
            }
            else
                return null;

        }


        public async Task<BoolResult> UpdateAsync(int id, UsersCourseUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserCourseRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("173");//کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد
            getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);
            getData.CenterName = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.CenterName, getData.CenterName);
            getData.Type = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Type, getData.Type);
            getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            getData.Level = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Level, getData.Level);
            getData.Duration = dto.Duration;
            getData.Year = dto.Year;
            getData.FileId = dto.FileId;
            getData.GradeValueType = dto.GradeValueType;
            getData.Degree = dto.Degree;
            getData.FromNumber = dto.FromNumber;
            getData.ToNumber = dto.ToNumber;
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.IsActiveYet = dto.IsActiveYet;

            await _UserCourseRepository.UpdateAsync(getData, cancellationToken);

            var elasticModel = new ElasticUserCourse
            {
                Id = getData.Id,
                UserId = getData.UserId,
                Title = getData.Title,
                CenterName = getData.CenterName,
                Date = getData.Year
            };

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }



        public async Task<ServiceResult<UsersCourseOuputDTOList>> GetByParams(UsersCourseListFilterVM model)
        {
            var mappingModel = model.Adapt<UsersCourseListFilterVM>();
            mappingModel.UserId = _requestInfo.UserId;

            int PageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = model?.pageSize ?? _pagingSettings.PageSize;

            var result = await _UserCourseRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<UsersCourseOuputDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                item.CenterName = LanguageManager.FilterByLanguage(item.CenterName, _requestLanguage.Language).data;
                item.Type = LanguageManager.FilterByLanguage(item.Type, _requestLanguage.Language).data;
                AttachmentVM Attachment = new AttachmentVM();
                if (item.FileId != null)
                    item.Attachments = await _documentService.GetFileAsync(item.FileId.Value, CancellationToken.None);

            }
            return new ServiceResult<UsersCourseOuputDTOList>()
            {
                data = new UsersCourseOuputDTOList()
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

