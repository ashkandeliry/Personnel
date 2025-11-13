using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;

namespace PersonelManagement.Infrastructure.DAL
{
    public class TokenRepository : Repository<Token>, ITokenRepository
    {
        public TokenRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }

        public Task<PagedResult<Token>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<List<Token>> ListByToken(string Token, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<Token>> ListByUserId(long UserId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<List<Token>> ListByUserIdNoPaging(long UserId, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<Token>> ListByUserOrgId(long UserOrgId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
        //TODO move to sp
        /*
		public async Task<PagedResult<Token>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
		{
			int TotalCount = 0;
			TotalCount = await Table.CountAsync(cancellationToken);
			return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
		}
        public async Task<PagedResult<Token>> ListByUserId(long UserId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => w.UserId == UserId).CountAsync(cancellationToken);
            return await Table.Where(w => w.UserId == UserId).GetPagedAsync(pageIndex, pageSize, TotalCount, cancellationToken);
        }

        public async Task<List<Token>> ListByToken(string Token, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.Jwttoken == Token).ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<Token>> ListByUserOrgId(long UserOrgId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => w.UserId == UserOrgId).CountAsync(cancellationToken);
            return await Table.Where(w => w.UserId == UserOrgId).GetPagedAsync(pageIndex, pageSize, TotalCount, cancellationToken);

        }

        public async Task<List<Token>> ListByUserIdNoPaging(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId).ToListAsync(cancellationToken);
        }
         */
    }
}

