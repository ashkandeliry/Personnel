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
using GetWay.Share.Model.Enums;
using MultiLanguage.Helper;
using HRBoxLibrary.Helper.Enum;
using System.Transactions;
using GetWay.Share.Model;
using Mapster;
using GetWay.Core.Model;

namespace PersonelManagement.Domain
{
    public class UserDetailService : Service<UserDetail, UserDetailInsertInputVM, BoolResult, UserDetailUpdateInputVM, BoolResult, object, BoolResult, object, UserDetailOuputDTO, UserDetailListFilterVM, UserDetailOuputDTO>, IUserDetailService
    {
        private readonly IUserDetailRepository _UserDetailRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserDetailLogService _userDetailLogService;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IUserRepository _userRepository;
        public UserDetailService(IUserDetailRepository UserDetailRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserDetailLogService userDetailLogService, IRequestLanguage requestLanguage, IUserRepository userRepository) : base(UserDetailRepository, mapper)
        {
            _UserDetailRepository = UserDetailRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userDetailLogService = userDetailLogService;
            _requestLanguage = requestLanguage;
            _userRepository = userRepository;
        }

        public async Task<BoolResult> CreateAsync(UserDetailInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserDetail objUser = dto.Adapt<UserDetail>();
            //UserDetail objUser = _mapper.Map<UserDetail>(dto);
            objUser.CreatedByUserId = _requestInfo.UserId;
            objUser.CreatedOnDate = DateTime.Now;
            objUser.RecordStatus = (byte)RecordStatus.On;
            objUser.IsDelete = false;
            objUser.Biography = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Biography);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserDetailRepository.AddEntityAsync(objUser, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserDetailRepository.UpdateAsync(getData, cancellationToken);
                await _userDetailLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<List<SmallUserDto>> GetAllEmployee(string states, string name, CancellationToken cancellationToken)
        {
            if (_requestInfo.UserId <= 0)
                return null;

            List<SmallUserDto> userList = new List<SmallUserDto>();
            var user = _userRepository.GetById(_requestInfo.UserId);
            var orgId = (int)user.DefaultOrganizationId;
            var stateEnums = new int[] { (int)UserOrganizationState.Employee, (int)UserOrganizationState.UserEmployee };
            if (states != "-1" && !string.IsNullOrEmpty(states) && states != null && states != "")
            {
                stateEnums = StringGenerator.GetIntListFromText(states).ToArray();
            }
            var users = await _userRepository.SearchUsers(new Core.Model.User.UserDapper.Filter_User_Model { orgId = orgId , displayName = name , pageIndex = 1 , pageSize = 1000 });

            foreach (var item in users.data.result)
            {
                var userItem = _mapper.Map<SmallUserDto>(item);
                userList.Add(userItem);
            }
            return userList;
        }

        public async Task<UserDetailOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Biography, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<UserDetailOuputDTO>();
                    res.Biography = LanguageManager.FilterByLanguage(getData.Biography, _requestLanguage.Language).data;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }

        public async Task<UserDetailOuputDTO> GetByUserIdAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByUserId(id, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                return _mapper.Map<UserDetailOuputDTO>(getData);
            }
            else
                return null;
        }

        public async Task<UserDetail> GetUserDetailByUserIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _UserDetailRepository.GetByUserId(id, cancellationToken);
        }
        public async Task<BoolResult> UpdateAsync(long id, UserDetailUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserDetailRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            //getData = dto.Adapt<UserDetail>();
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dto.Biography))
                getData.Biography = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Biography, getData.Biography);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserDetailRepository.UpdateAsync(getData, cancellationToken);
                //TODO
                //   await _userDetailLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

