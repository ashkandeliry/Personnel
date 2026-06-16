using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource
{
	public interface IDocumentRepository : IRepository<Document>
	{
        Task<SPResult<DocumentOuputDTOList>> GetByParam(DocumentListFilterVM model);

        Task<Document?> GetByUserIdAndDocumentTypeId(long userId, int DocumentTypeId, CancellationToken cancellationToken);
		Task<List<Document>> GetByDocumentTypeId (long documentTypeId, CancellationToken cancellationToken);
	}
}

