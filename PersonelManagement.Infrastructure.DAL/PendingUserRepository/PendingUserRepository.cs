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
    public class PendingUserRepository : Repository<PendingUser>, IPendingUserRepository
    {
        public PendingUserRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }

        public async Task<PendingUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            return await Table.Where(o => o.Username == username).FirstOrDefaultAsync();
        }
    }
}

