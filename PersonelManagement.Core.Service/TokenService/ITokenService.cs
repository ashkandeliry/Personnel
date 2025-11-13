using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
	public interface ITokenService : IService<Token,TokenInsertInputVM,BoolResult,TokenUpdateInputVM,BoolResult,object,BoolResult,object,TokenOuputDTO,TokenListFilterVM,TokenOuputDTO>
	{
        public Task<BoolResult> CreateAsync(TokenInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, TokenUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<TokenOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<TokenOuputDTO>> ListAsync(TokenListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
    }
}

