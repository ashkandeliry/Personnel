using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
    public interface IDocumentService : IService<Document, DocumentInsertInputVM, BoolResult, DocumentUpdateInputVM, BoolResult, object, BoolResult, object, DocumentOuputDTO, DocumentListFilterVM, DocumentOuputDTO>
    {
        public Task<BoolResult> CreateAsync(DocumentInsertInputVM dto, CancellationToken cancellationToken);
        Task<BoolResult> CreateByCodeAsync(DocumentInsertInputByCodeVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<DocumentOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        Task<DocumentCodeOuputDTO?> GetByUsreIdAndCodeAsync(long usreId, int code, CancellationToken cancellationToken);
        public Task<PagedResult<DocumentOuputDTO>> ListAsync(DocumentListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, DocumentUpdateInputVM dto, CancellationToken cancellationToken);
    }
}

