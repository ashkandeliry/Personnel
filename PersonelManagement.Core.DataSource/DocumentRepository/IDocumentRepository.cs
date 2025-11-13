using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Service.Core.DataSource;
namespace PersonelManagement.Core.DataSource
{
	public interface IDocumentRepository : IRepository<Document>
	{
		Task<PagedResult<Document>> List(long userId, int PageIndex, int Pagesize, CancellationToken cancellationToken);

        Task<Document?> GetByUserIdAndDocumentTypeId(long userId, int DocumentTypeId, CancellationToken cancellationToken);
	}
}

