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
namespace PersonelManagement.Domain
{
    public class UserHealthService : Service<UserHealthRecord, UsersHealthInsertInputVM, BoolResult, UsersHealthUpdateInputVM, BoolResult, object, BoolResult, object, UsersHealthOuputDTO, UsersHealthListFilterVM, UsersHealthOuputDTO>, IUserHealthService
    {
        private readonly IUsersHealthRepository _UserHealthRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserHealthLogService _UserHealthLogService;
        private readonly IRequestLanguage _requestLanguage;

        public UserHealthService(IUsersHealthRepository UserHealthRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserHealthLogService UserHealthLogService, IRequestLanguage requestLanguage) : base(UserHealthRepository, mapper)
        {
            _UserHealthRepository = UserHealthRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _UserHealthLogService = UserHealthLogService;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(UsersHealthInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserHealthRecord objUser = dto.Adapt<UserHealthRecord>();
            objUser.CreatedByUserId = _requestInfo.UserId;
            objUser.CreatedOnDate = DateTime.Now;
            //objUser.RecordStatus = (byte)RecordStatus.On;//TODO
            objUser.IsDelete = false;
            objUser.UserId  = dto.UserId;
            objUser.Type = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Type);
            objUser.DrugAddiction = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.DrugAddiction);
            objUser.Smooking = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Smooking);
            objUser.BloodType = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BloodType);
            objUser.GastrointestinalDisease = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.GastrointestinalDisease);
            objUser.AlcholConsumption = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.AlcholConsumption);
            objUser.MusculoskeletalDisease = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.MusculoskeletalDisease);
            objUser.MentalHealthCondition = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.MentalHealthCondition);
            objUser.BloodSugarLevel = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BloodSugarLevel);
            objUser.VitaminDlevel = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.VitaminDlevel);
            objUser.BloodPressure = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BloodPressure);
            objUser.LiverEnzemStatus = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.LiverEnzemStatus);
            objUser.Audiomentry = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Audiomentry);
            objUser.BreathTest = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BreathTest);
            objUser.VisionTest = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.VisionTest);
            objUser.Ecg = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Ecg);
            objUser.BloodLipidLevel = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BloodLipidLevel);
            objUser.BloodIronLevel = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.BloodIronLevel);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserHealthRepository.AddEntityAsync(objUser, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserHealthRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserHealthRepository.UpdateAsync(getData, cancellationToken);
                await _UserHealthLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UsersHealthOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserHealthRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Type, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<UsersHealthOuputDTO>();
                    res.Type = LanguageManager.FilterByLanguage(getData.Type, _requestLanguage.Language).data;
                    res.DrugAddiction = LanguageManager.FilterByLanguage(getData.DrugAddiction, _requestLanguage.Language).data;
                    res.Smooking = LanguageManager.FilterByLanguage(getData.Smooking, _requestLanguage.Language).data;
                    res.BloodType = LanguageManager.FilterByLanguage(getData.BloodType, _requestLanguage.Language).data;
                    res.GastrointestinalDisease = LanguageManager.FilterByLanguage(getData.GastrointestinalDisease, _requestLanguage.Language).data;
                    res.AlcholConsumption = LanguageManager.FilterByLanguage(getData.AlcholConsumption, _requestLanguage.Language).data;
                    res.MusculoskeletalDisease = LanguageManager.FilterByLanguage(getData.MusculoskeletalDisease, _requestLanguage.Language).data;
                    res.MentalHealthCondition = LanguageManager.FilterByLanguage(getData.MentalHealthCondition, _requestLanguage.Language).data;
                    res.BloodSugarLevel = LanguageManager.FilterByLanguage(getData.BloodSugarLevel, _requestLanguage.Language).data;
                    res.VitaminDlevel = LanguageManager.FilterByLanguage(getData.VitaminDlevel, _requestLanguage.Language).data;
                    res.BloodPressure = LanguageManager.FilterByLanguage(getData.BloodPressure, _requestLanguage.Language).data;
                    res.LiverEnzemStatus = LanguageManager.FilterByLanguage(getData.LiverEnzemStatus, _requestLanguage.Language).data;
                    res.Audiomentry = LanguageManager.FilterByLanguage(getData.Audiomentry, _requestLanguage.Language).data;
                    res.BreathTest = LanguageManager.FilterByLanguage(getData.BreathTest, _requestLanguage.Language).data;
                    res.VisionTest = LanguageManager.FilterByLanguage(getData.VisionTest, _requestLanguage.Language).data;
                    res.Ecg = LanguageManager.FilterByLanguage(getData.Ecg, _requestLanguage.Language).data;
                    res.BloodLipidLevel = LanguageManager.FilterByLanguage(getData.BloodLipidLevel, _requestLanguage.Language).data;
                    res.BloodIronLevel = LanguageManager.FilterByLanguage(getData.BloodIronLevel, _requestLanguage.Language).data;

                    res.User = new User_On_UsersHealthGetInputVM
                    {
                        DisplayName = LanguageManager.FilterByLanguage(getData.User.DisplayName, _requestLanguage.Language).data,
                        FirstName = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(getData.User.LastName, _requestLanguage.Language).data,
                    };

                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }


        public async Task<BoolResult> UpdateAsync(long id, UsersHealthUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserHealthRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            //getData = dto.Adapt<UserHealth>();
            dto.Adapt(getData);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.UserId = dto.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(dto.BloodIronLevel))
                getData.BloodIronLevel = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.BloodIronLevel, getData.BloodIronLevel);

            if (!string.IsNullOrWhiteSpace(dto.BloodLipidLevel))
                getData.BloodLipidLevel = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.BloodLipidLevel, getData.BloodLipidLevel);

            if (!string.IsNullOrWhiteSpace(dto.Ecg))
                getData.Ecg = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Ecg, getData.Ecg);

            if (!string.IsNullOrWhiteSpace(dto.BreathTest))
                getData.BreathTest = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.BreathTest, getData.BreathTest);

            if (!string.IsNullOrWhiteSpace(dto.Audiomentry))
                getData.Audiomentry = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Audiomentry, getData.Audiomentry);

            if (!string.IsNullOrWhiteSpace(dto.LiverEnzemStatus))
                getData.LiverEnzemStatus = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.LiverEnzemStatus, getData.LiverEnzemStatus);

            if (!string.IsNullOrWhiteSpace(dto.BloodPressure))
                getData.BloodPressure = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.BloodPressure, getData.BloodPressure);

            if (!string.IsNullOrWhiteSpace(dto.VitaminDlevel))
                getData.VitaminDlevel = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.VitaminDlevel, getData.VitaminDlevel);

            if (!string.IsNullOrWhiteSpace(dto.BloodSugarLevel))
                getData.BloodSugarLevel = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.BloodSugarLevel, getData.BloodSugarLevel);

            if (!string.IsNullOrWhiteSpace(dto.MentalHealthCondition))
                getData.MentalHealthCondition = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.MentalHealthCondition, getData.MentalHealthCondition);

            if (!string.IsNullOrWhiteSpace(dto.MusculoskeletalDisease))
                getData.MusculoskeletalDisease = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.MusculoskeletalDisease, getData.MusculoskeletalDisease);

            if (!string.IsNullOrWhiteSpace(dto.AlcholConsumption))
                getData.AlcholConsumption = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.AlcholConsumption, getData.AlcholConsumption);

            if (!string.IsNullOrWhiteSpace(dto.GastrointestinalDisease))
                getData.GastrointestinalDisease = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.GastrointestinalDisease, getData.GastrointestinalDisease);

            if (!string.IsNullOrWhiteSpace(dto.BloodType))
                getData.BloodType = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.BloodType, getData.BloodType);

            if (!string.IsNullOrWhiteSpace(dto.Smooking))
                getData.Smooking = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Smooking, getData.Smooking);

            if (!string.IsNullOrWhiteSpace(dto.DrugAddiction))
                getData.DrugAddiction = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.DrugAddiction, getData.DrugAddiction);

            if (!string.IsNullOrWhiteSpace(dto.Type))
                getData.Type = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Type, getData.Type);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;


            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserHealthRepository.UpdateAsync(getData, cancellationToken);
                await _UserHealthLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<PagedResult<UsersHealthOuputDTO>> ListAsync(UsersHealthListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            var PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            var PageSize = pageSize ?? _pagingSettings.PageSize;
            var data = await _UserHealthRepository.ListAsync(PageIndex, PageSize, dto.UserId, cancellationToken);
            PagedResult<UsersHealthOuputDTO> PagedData = new PagedResult<UsersHealthOuputDTO>
            {
                CurrentPage = data.CurrentPage,
                PageCount = data.PageCount,
                PageSize = data.PageSize,
                RowCount = data.RowCount,
                TotalCount = data.TotalCount
            };

            foreach (var getData in data.Results)
            {
                var filterData = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language);
                if (filterData != null)
                {
                    var res = getData.Adapt<UsersHealthOuputDTO>();
                    res.Type = LanguageManager.FilterByLanguage(getData.Type, _requestLanguage.Language).data;
                    res.DrugAddiction = LanguageManager.FilterByLanguage(getData.DrugAddiction, _requestLanguage.Language).data;
                    res.Smooking = LanguageManager.FilterByLanguage(getData.Smooking, _requestLanguage.Language).data;
                    res.BloodType = LanguageManager.FilterByLanguage(getData.BloodType, _requestLanguage.Language).data;
                    res.GastrointestinalDisease = LanguageManager.FilterByLanguage(getData.GastrointestinalDisease, _requestLanguage.Language).data;
                    res.AlcholConsumption = LanguageManager.FilterByLanguage(getData.AlcholConsumption, _requestLanguage.Language).data;
                    res.MusculoskeletalDisease = LanguageManager.FilterByLanguage(getData.MusculoskeletalDisease, _requestLanguage.Language).data;
                    res.MentalHealthCondition = LanguageManager.FilterByLanguage(getData.MentalHealthCondition, _requestLanguage.Language).data;
                    res.BloodSugarLevel = LanguageManager.FilterByLanguage(getData.BloodSugarLevel, _requestLanguage.Language).data;
                    res.VitaminDlevel = LanguageManager.FilterByLanguage(getData.VitaminDlevel, _requestLanguage.Language).data;
                    res.BloodPressure = LanguageManager.FilterByLanguage(getData.BloodPressure, _requestLanguage.Language).data;
                    res.LiverEnzemStatus = LanguageManager.FilterByLanguage(getData.LiverEnzemStatus, _requestLanguage.Language).data;
                    res.Audiomentry = LanguageManager.FilterByLanguage(getData.Audiomentry, _requestLanguage.Language).data;
                    res.BreathTest = LanguageManager.FilterByLanguage(getData.BreathTest, _requestLanguage.Language).data;
                    res.Ecg = LanguageManager.FilterByLanguage(getData.Ecg, _requestLanguage.Language).data;
                    res.BloodLipidLevel = LanguageManager.FilterByLanguage(getData.BloodLipidLevel, _requestLanguage.Language).data;
                    res.BloodIronLevel = LanguageManager.FilterByLanguage(getData.BloodIronLevel, _requestLanguage.Language).data;
                    res.VisionTest = LanguageManager.FilterByLanguage(getData.VisionTest, _requestLanguage.Language).data;
                    res.User = new User_On_UsersHealthGetInputVM
                    {
                        DisplayName = LanguageManager.FilterByLanguage(getData.User.DisplayName, _requestLanguage.Language).data,
                        FirstName = LanguageManager.FilterByLanguage(getData.User.FirstName, _requestLanguage.Language).data,
                        LastName = LanguageManager.FilterByLanguage(getData.User.LastName, _requestLanguage.Language).data,
                    };
                    PagedData.Results.Add(res);
                }
            }
            return PagedData;
        }

    }
}

