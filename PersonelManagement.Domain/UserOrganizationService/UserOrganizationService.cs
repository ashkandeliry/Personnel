using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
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
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Transactions;
using static PersonelManagement.Core.Model.UserOrganization.UserOrganizationDapper;
namespace PersonelManagement.Domain
{
    public class UserOrganizationService : Service<UserOrganization, UserOrganizationInsertInputVM, BoolResult, UserOrganizationUpdateInputVM, BoolResult, object, BoolResult, object, UserOrganizationOuputDTO, UserOrganizationListFilterVM, UserOrganizationListOuputDTO>, IUserOrganizationService
    {
        private readonly IUserOrganizationRepository _UserOrganizationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IUserOrganizationLogService _userOrganizationLogService;

        public UserOrganizationService(IUserOrganizationRepository UserOrganizationRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IUserOrganizationLogService userOrganizationLogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(UserOrganizationRepository, mapper)
        {
            _UserOrganizationRepository = UserOrganizationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _userOrganizationLogService = userOrganizationLogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(UserOrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserOrganization obj = dto.Adapt<UserOrganization>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserOrganizationRepository.AddEntityAsync(obj, cancellationToken);
                transaction.Complete();

            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserOrganizationRepository.UpdateAsync(getData, cancellationToken);
                await _userOrganizationLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserOrganizationOuputDTO> GetByUserAndOrganizationId(long userId, long OrganizationId, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByUserAndOrganizationId(OrganizationId, userId, cancellationToken);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOrganizationOuputDTO>();
                return res;
            }
            else
                return null;

        }
        public async Task<List<UserOrganizationOuputDTO>> ListByUserIdAsync(long userId, CancellationToken cancellationToken)
        {
            var model = new Subsidy_UserOrganization_List_Input_Model()
            {
                userId = userId,
                pageIndex = 1,
                pageSize = int.MaxValue,
            };
            var userOrganization = await _UserOrganizationRepository.GetByParam(model);
            var result = userOrganization.data.result.Adapt<List<UserOrganizationOuputDTO>>();
            return result;

        }

        public async Task<List<UserOrganizationOuputDTO>> ListByOrganizationIdAndDisplaynameAsync(long OrganizationId, string? name, CancellationToken cancellationToken)
        {
            var model = new Subsidy_UserOrganization_List_Input_Model()
            {
                orgId = OrganizationId,
                displayName = name,
                pageIndex = 1,
                pageSize = int.MaxValue,
            };
            var userOrganization = await _UserOrganizationRepository.GetByParam(model);
            var result = userOrganization.data.result.Adapt<List<UserOrganizationOuputDTO>>();
            return result;
        }

        public async Task<UserOrganizationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Organization);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOrganizationOuputDTO>();
                return res;
            }
            else
                return null;

        }
        public async Task<ServiceResult<Subsidy_UserOrganization_List_Output_DTO>> GetByParams(UserOrganization_Dto model)
        {
            var mappingModel = model.Adapt<Subsidy_UserOrganization_List_Input_Model>();
            var result = await _UserOrganizationRepository.GetByParam(mappingModel);

            if (result == null)
                return new ServiceResult<Subsidy_UserOrganization_List_Output_DTO>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };

            return new ServiceResult<Subsidy_UserOrganization_List_Output_DTO>()
            {
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
                data = new Subsidy_UserOrganization_List_Output_DTO()
                {
                    result = result.data.result.Adapt<List<Subsidy_UserOrganization_Get_DTO>>(),
                    totalCount = result.data.totalCount,
                }
            };
        }

        public async Task<BoolResult> UpdateAsync(long id, UserOrganizationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserOrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return new BoolResult() { Data = false, Message = "Data Not Found" };

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserOrganizationRepository.UpdateAsync(getData, cancellationToken);
                await _userOrganizationLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
  

    }
}

