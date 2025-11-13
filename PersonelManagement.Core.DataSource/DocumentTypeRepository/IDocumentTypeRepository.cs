using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
    public interface IDocumentTypeRepository : IRepository<DocumentType>
    {
        Task<PagedResult<DocumentType>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<DocumentType?> GetByCodeAsync(int code, CancellationToken cancellationToken);
    }
}

