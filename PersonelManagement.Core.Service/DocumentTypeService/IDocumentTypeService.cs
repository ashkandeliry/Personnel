using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Microsoft.AspNetCore.Mvc;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Core.Service
{
    public interface IDocumentTypeService : IService<DocumentType, DocumentTypeInsertInputVM, BoolResult, DocumentTypeUpdateInputVM, BoolResult, object, BoolResult, object, DocumentTypeOuputDTO, DocumentTypeListFilterVM, DocumentTypeOuputDTO>
    {
        public Task<BoolResult> CreateAsync(DocumentTypeInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, DocumentTypeUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<DocumentTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<DocumentTypeOuputDTO?> GetByCodeAsync(int code, CancellationToken cancellationToken);
        public Task<PagedResult<DocumentTypeOuputDTO>> ListAsync(DocumentTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
    }
}

