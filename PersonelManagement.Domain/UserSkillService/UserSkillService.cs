using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.SkillModels;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Transactions;
namespace PersonelManagement.Domain
{
    public class UserSkillService : Service<UserSkill, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult, object, BoolResult, object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>,
        IUserSkillService
    {
        private readonly IUserSkillRepository _userSkillRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserSkillLogService _LogService;
        private readonly IRequestLanguage _requestLanguage;
        private readonly ISkillService _SkillService;

        public UserSkillService(IUserSkillRepository userSkillRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IUserSkillLogService LogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage, ISkillService skillService) : base(userSkillRepository, mapper)
        {
            _userSkillRepository = userSkillRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _LogService = LogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _SkillService = skillService;
        }

        public async Task<BoolResult> CreateAsync(CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            UserSkill obj = dto.Adapt<UserSkill>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.LastModifiedOnDate = DateTime.Now;
            obj.LastModifiedByUserId = _requestInfo.UserId;
            obj.RecordStatus = (byte)RecordStatus.On;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _userSkillRepository.AddEntityAsync(obj, cancellationToken);
                transaction.Complete();
            }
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

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _userSkillRepository.UpdateAsync(getData, cancellationToken);
                await _LogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

   
        public async Task<PagedListUserSkillResponseDto> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _userSkillRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Skill);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<PagedListUserSkillResponseDto>();
                res.SkillName = LanguageManager.FilterByLanguage(getData.Skill.Title, _requestLanguage.Language).data;

                return res;
            }
            else
                return null;

        }
        public async Task<PagedResult<UserSkillDTO>> ListAsync(UserSkill_List_Input_Model dto, int? pageSize, int? pageIndex)
        {
            return await GetByParams(dto.Type,dto.UserId, pageSize, pageIndex);
        }
        private async Task<PagedResult<UserSkillDTO>> GetByParams(byte? type, long? userId, int? pageSize, int? pageIndex)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;
            UserSkill_List_Input_Dal_Model dalMode = new UserSkill_List_Input_Dal_Model();
            dalMode.pageIndex = pageIndex;
            dalMode.pageSize = PageSize;
            dalMode.UserId = userId;
            dalMode.Type = type;
            var getData = await _userSkillRepository.GetByParams(dalMode);

            if (getData.data.totalCount <= 0)
                return null;

            PagedResult<UserSkillDTO> result = new PagedResult<UserSkillDTO>();
            result.Results = getData.data.result.Adapt<List<UserSkillDTO>>();
            result.TotalCount = getData.data.totalCount;
            result.PageSize = PageSize;
            result.CurrentPage = PageIndex;
            foreach (var item in result.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                }
            }
            return result;
        }

        public async Task<BoolResult> UpdateAsync(long id, UpdateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var getData = await _userSkillRepository.GetByIdAsync(cancellationToken,id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.SkillId = dto.SkillId;
            getData.UserId = dto.UserId;
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _userSkillRepository.UpdateAsync(getData, cancellationToken);
                await _LogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        //public async Task<List<long?>> GetAllUserSkillAsync(long userId, int type, CancellationToken cancellationToken)
        //{
        //   return await _service.GetAllUserSkillAsync(userId, type,cancellationToken);
        //}
    }
}

