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
using GetWay.Share.Model.Enums;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using MultiLanguage.Helper;
using System.Transactions;
using HRBoxLibrary.Helper;
using Mapster;
namespace PersonelManagement.Domain
{
    public class TokenService : Service<Token, TokenInsertInputVM, BoolResult, TokenUpdateInputVM, BoolResult, object, BoolResult, object, TokenOuputDTO, TokenListFilterVM, TokenOuputDTO>, ITokenService
    {
        private readonly ITokenRepository _TokenRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;

        public TokenService(ITokenRepository TokenRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestInfo requestInfo) : base(TokenRepository, mapper)
        {
            _TokenRepository = TokenRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
        }
        public async Task<BoolResult> CreateAsync(TokenInsertInputVM dto, CancellationToken cancellationToken)
        {
            var obj = dto.Adapt<Token>();
            //var obj = _mapper.Map<Token>(dto);
            obj.Id = Guid.NewGuid();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;

            await _TokenRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _TokenRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            await _TokenRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<TokenOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _TokenRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<TokenOuputDTO>();
                //var res = _mapper.Map<TokenOuputDTO>(getData);
                return res;
            }
            else
                return null;
        }

        public async Task<PagedResult<TokenOuputDTO>> ListAsync(TokenListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _TokenRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<TokenOuputDTO> PagedData = new PagedResult<TokenOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, TokenUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _TokenRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            //getData = dto.Adapt<Token>();
            dto.Adapt(getData);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            await _TokenRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
    }
}

