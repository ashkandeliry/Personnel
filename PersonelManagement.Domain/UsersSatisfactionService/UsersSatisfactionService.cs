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
using static GetWay.Core.Model.Enums;
using MultiLanguage.Helper;
using HRBoxLibrary.Helper;
namespace PersonelManagement.Domain
{
	public class UsersSatisfactionService : Service<UsersSatisfaction,UsersSatisfactionInsertInputVM,BoolResult,UsersSatisfactionUpdateInputVM,BoolResult,object,BoolResult,object,UsersSatisfactionOuputDTO,UsersSatisfactionListFilterVM,UsersSatisfactionOuputDTO>,IUsersSatisfactionService
	{
		private readonly IUsersSatisfactionRepository _UsersSatisfactionRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
        private readonly IRequestLanguage _requestLanguage;
        public UsersSatisfactionService(IUsersSatisfactionRepository UsersSatisfactionRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestLanguage requestLanguage) : base(UsersSatisfactionRepository, mapper)
        {
            _UsersSatisfactionRepository = UsersSatisfactionRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> Create(CreateSatisfactionVM model, CancellationToken cancellationToken)
        {
            UsersSatisfaction _data = new UsersSatisfaction
            {
                CreatedOnDate = DateTime.Now,
                UserId = model.UserId,
                OrganizationId = model.OrganizationId,
                SatisfactionType = (byte)model.Type
            };
            var res = await _UsersSatisfactionRepository.AddEntityAsync(_data, cancellationToken);
            return new BoolResult { Data = true, Message = "عملیات با موفقیت انجام شد" };
        }

        public async Task<List<GetSatisfactionsDTO>> ListByMonthAndYear(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("فیلترهای سال و ماه و روز را وارد نمایید ");
            var getData = await _UsersSatisfactionRepository.List(model.Year!.Value, model.Month!.Value, null, cancellationToken);
            getData = getData.DistinctBy(d => d.CreatedOnDate).ToList();
            List<GetSatisfactionsDTO> res = new List<GetSatisfactionsDTO>();
            foreach (var item in getData)
            {
                res.Add(new GetSatisfactionsDTO
                {
                    Date = item.CreatedOnDate,
                    Lvl1Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl1).Count(),
                    Lvl2Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl2).Count(),
                    Lvl3Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl3).Count(),
                    Lvl4Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl4).Count(),
                });
            }

            return res;
        }

        public async Task<List<GetSatisfactionsDTO>> ListByMonthAndYearAndUserId(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("فیلترهای سال و ماه و روز را وارد نمایید ");
            var getData = await _UsersSatisfactionRepository.List(model.Year!.Value, model.Month!.Value, model.UserId, cancellationToken);
            getData = getData.DistinctBy(d => d.CreatedOnDate).ToList();
            List<GetSatisfactionsDTO> res = new List<GetSatisfactionsDTO>();
            foreach (var item in getData)
            {
                res.Add(new GetSatisfactionsDTO
                {
                    Date = item.CreatedOnDate,
                    Lvl1Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl1).Count(),
                    Lvl2Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl2).Count(),
                    Lvl3Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl3).Count(),
                    Lvl4Count = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl4).Count(),
                });
            }

            return res;
        }
        
        public async Task<List<GetSatisfactionsByUserDTO>> ListByMonthAndYearAndDay(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Day == null || model.Month == null || model.Year == null)
                throw new Exception("فیلترهای سال و ماه و روز را وارد نمایید ");
            var getData = await _UsersSatisfactionRepository.ListByDate(model.Year!.Value, model.Month!.Value, model.Day!.Value, cancellationToken);
            getData = getData.DistinctBy(d => d.CreatedOnDate).ToList();
            List<GetSatisfactionsByUserDTO> res = new List<GetSatisfactionsByUserDTO>();
            foreach (var item in getData)
            {
                res.Add(new GetSatisfactionsByUserDTO
                {
                    DisplayName = item.User.DisplayName,
                    FirstName = LanguageManager.FilterByLanguage(item.User.FirstName , _requestLanguage.Language).data,
                    LastName = LanguageManager.FilterByLanguage(item.User.LastName, _requestLanguage.Language).data,
                    Lvl = (SatisfactionsType)item.SatisfactionType,
                });
            }

            return res;
        }

    }
}

