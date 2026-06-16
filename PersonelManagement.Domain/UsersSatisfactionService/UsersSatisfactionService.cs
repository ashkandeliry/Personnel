using HRBoxLibrary.Helper;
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
using static Personel.Core.Model.Enums;

namespace PersonelManagement.Domain
{
	public class UsersSatisfactionService : IUsersSatisfactionService //Service<UsersSatisfaction,UsersSatisfactionInsertInputVM,BoolResult,UsersSatisfactionUpdateInputVM,BoolResult,object,BoolResult,object,UsersSatisfactionOuputDTO,UsersSatisfactionListFilterVM,UsersSatisfactionOuputDTO>,IUsersSatisfactionService
	{
		private readonly IUsersSatisfactionRepository _UsersSatisfactionRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IRequestInfo _requestInfo;
        private readonly IUserService _UserService;
        private readonly IDocumentService _DocumentService;
        private readonly IUserDetailService _UserDetailService;


        public UsersSatisfactionService(IUsersSatisfactionRepository UsersSatisfactionRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, 
            IRequestLanguage requestLanguage, IUserDetailService userDetailService , IRequestInfo requestInfo, IUserService UserService, IDocumentService documentService) //: base(UsersSatisfactionRepository, mapper)
        {
            _UsersSatisfactionRepository = UsersSatisfactionRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestLanguage = requestLanguage;
            _requestInfo = requestInfo;
            _UserService = UserService;
            _DocumentService = documentService;
            _UserDetailService = userDetailService;
        }


        public async Task<BoolResult> Create(CreateSatisfactionVM model, CancellationToken cancellationToken)
        {
            UsersSatisfaction _data = new UsersSatisfaction
            {
                CreatedOnDate = DateTime.Now,
                UserId = _requestInfo.UserId,
                OrganizationId = _requestInfo.OrganizationId,
                PositionId= _requestInfo.PositionId,
                SatisfactionType = (byte)model.Type
            };
            var res = await _UsersSatisfactionRepository.AddEntityAsync(_data, cancellationToken);
            return new BoolResult { Data = true, Message = "200" };//عملیات با موفقیت انجام شد
        }

        public async Task<List<GetSatisfactionsDTO>> ListByYear_Month(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("179");//فیلترهای سال و ماه و روز را وارد نمایید 
            var getData = await _UsersSatisfactionRepository.ListByYear_Month_UserId(model.Year!.Value, model.Month!.Value, null, cancellationToken);
            getData = getData.DistinctBy(d => d.CreatedOnDate).ToList();
            List<GetSatisfactionsDTO> res = new List<GetSatisfactionsDTO>();
            foreach (var item in getData)
            {
                res.Add(new GetSatisfactionsDTO
                {
                    Date = item.CreatedOnDate,
                    BigSmile = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl1).Count(),
                    Smile = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl2).Count(),
                    Frown = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl3).Count(),
                    Sad = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.UserId == item.UserId && w.SatisfactionType == (byte)SatisfactionsType.lvl4).Count(),
                });
            }

            return res;
        }

        public async Task<List<GetSatisfactionsDTO>> ListByYear_Month_UserId(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("179 ");//فیلترهای سال و ماه و روز را وارد نمایید 
            var getData = await _UsersSatisfactionRepository.ListByYear_Month_UserId(model.Year!.Value, model.Month!.Value, _requestInfo.UserId, cancellationToken);
            getData = getData.DistinctBy(d => d.CreatedOnDate).ToList();
            List<GetSatisfactionsDTO> res = new List<GetSatisfactionsDTO>();
            foreach (var item in getData)
            {
                res.Add(new GetSatisfactionsDTO
                {
                    Date = item.CreatedOnDate,
                    BigSmile = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl1).Count(),
                    Smile = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl2).Count(),
                    Frown = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl3).Count(),
                    Sad = getData.Where(w => w.CreatedOnDate.Day == item.CreatedOnDate.Day && w.SatisfactionType == (byte)SatisfactionsType.lvl4).Count(),
                    userId=item.UserId,
                });
            }

            return res;
        }

        public async Task<List<GetSatisfactionsByUserDTO>> ListByYear_Month_Day(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Day == null || model.Month == null || model.Year == null)
                throw new Exception("179");//فیلترهای سال و ماه و روز را وارد نمایید 

            var getData = await _UsersSatisfactionRepository.ListByYear_Month_Day(model.Year!.Value, model.Month!.Value, model.Day!.Value, cancellationToken);
            getData = getData.DistinctBy(d => d.CreatedOnDate).ToList();

            var userOutput = await _UserService.GetAsync(_requestInfo.UserId, cancellationToken);
            List<GetSatisfactionsByUserDTO> res = new List<GetSatisfactionsByUserDTO>();
            foreach (var item in getData)
            {
                res.Add(new GetSatisfactionsByUserDTO
                {
                    FirstName = LanguageManager.FilterByLanguage(item.User.FirstName, _requestLanguage.Language).data,
                    LastName = LanguageManager.FilterByLanguage(item.User.LastName, _requestLanguage.Language).data,
                    Lvl = (SatisfactionsType)item.SatisfactionType,
                    PositionName = item.User.UserPositions.Select(o=>o.Position.Name).LastOrDefault(),
                    Attachment = userOutput.Profiles.LastOrDefault()
                });
            }

            return res;
        }
       
        public async Task<ServiceResult<GetSatisfactionsByUserDTOList>> GetByParams(GetSatisfactionsVM model)
        {
            var mappingModel = model.Adapt<GetSatisfactionsVM>();
            mappingModel.UserId=_requestInfo.UserId;
            var result = await _UsersSatisfactionRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<GetSatisfactionsByUserDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.FirstName= LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                item.LastName= LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data;
                //  item.DisplayName = item.User.DisplayName,
                // item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                // item.BusinessField = LanguageManager.FilterByLanguage(item.BusinessField, _requestLanguage.Language).data;
            }
            return new ServiceResult<GetSatisfactionsByUserDTOList>()
            {
                data = new GetSatisfactionsByUserDTOList()
                {
                    result = result.data.result,

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
        public async Task<List<GetSatisfactionsDTO>> ListByYear_Month_OranId(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("179");

  
            var getData = await _UsersSatisfactionRepository.ListByYear_Month_OranId(
                model.Year.Value,
                model.Month.Value,
                _requestInfo.OrganizationId,
                cancellationToken);

            var grouped = getData
    .Select(d => new GetSatisfactionsDTO
    {
        Date = d.CreatedOnDate,
        BigSmile = d.SatisfactionType == (byte)SatisfactionsType.lvl1 ? 1 : 0,
        Smile = d.SatisfactionType == (byte)SatisfactionsType.lvl2 ? 1 : 0,
        Frown = d.SatisfactionType == (byte)SatisfactionsType.lvl3 ? 1 : 0,
        Sad = d.SatisfactionType == (byte)SatisfactionsType.lvl4 ? 1 : 0,
        userId = d.UserId,
    })
    .OrderBy(o => o.Date)
    .ToList();


            return grouped;
        }

        public async Task<List<GetSatisfactionsDTO>> ListByYaer_Month_OrganId_UserId(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("179");


            var getData = await _UsersSatisfactionRepository.ListByYaer_Month_OrganId_UserId(
                model.Year.Value,
                model.Month.Value,
                _requestInfo.OrganizationId,
                _requestInfo.UserId,
                cancellationToken);

            var grouped = getData
                .GroupBy(d => d.CreatedOnDate.Date)
                .Select(g => new GetSatisfactionsDTO
                {
                    Date = g.Key,
                    BigSmile = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl1),
                    Smile = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl2),
                    Frown = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl3),
                    Sad = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl4)
                })
                .OrderBy(o => o.Date)
                .ToList();

            return grouped;
        }
        public async Task<List<GetSatisfactionsDTO>> ListByYaer_Month_PositionId_OranId(GetSatisfactionsVM model, CancellationToken cancellationToken)
        {
            if (model.Month == null || model.Year == null)
                throw new Exception("179");


            var getData = await _UsersSatisfactionRepository.ListByYaer_Month_PositionId_OranId(
                model.Year.Value,
                model.Month.Value,
                _requestInfo.PositionId,
                _requestInfo.OrganizationId,
                cancellationToken);

            var grouped = getData
                .GroupBy(d => d.CreatedOnDate.Date)
                .Select(g => new GetSatisfactionsDTO
                {
                    Date = g.Key,
                    BigSmile = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl1),
                    Smile = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl2),
                    Frown = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl3),
                    Sad = g.Count(x => x.SatisfactionType == (byte)SatisfactionsType.lvl4),
                   // userId=g.
                })
                .OrderBy(o => o.Date)
                .ToList();

            return grouped;
        }
    }
}

