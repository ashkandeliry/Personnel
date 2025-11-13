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
    public class DocumentRepository : Repository<Document>, IDocumentRepository
    {
        public DocumentRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }
        public async Task<PagedResult<Document>> List(long userId, int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete && w.UserId == userId).Include(i => i.DocumentType).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete && w.UserId == userId).Include(i => i.DocumentType).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<Document?> GetByUserIdAndDocumentTypeId(long userId, int DocumentTypeId, CancellationToken cancellationToken)
        {
            return await Table.Where(o => o.UserId == userId && o.DocumentTypeId == DocumentTypeId).FirstOrDefaultAsync(cancellationToken);
        }

    }
}

