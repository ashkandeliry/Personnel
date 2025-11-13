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
    public class DocumentTypeRepository : Repository<DocumentType>, IDocumentTypeRepository
    {
        public DocumentTypeRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }
        public async Task<PagedResult<DocumentType>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.Where(w => !w.IsDelete).CountAsync(cancellationToken);
            return await Table.Where(w => !w.IsDelete).GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }
        public async Task<DocumentType?> GetByCodeAsync(int code, CancellationToken cancellationToken)
        {
            return await Table.Where(o => o.Code == code).FirstOrDefaultAsync(cancellationToken);
        }

    }
}

