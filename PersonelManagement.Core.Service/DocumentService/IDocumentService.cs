using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels.CommonModels;

namespace PersonelManagement.Core.Service
{
    public interface IDocumentService : IService<Document, DocumentInsertInputVM, BoolResult, DocumentUpdateInputVM, BoolResult, object, BoolResult, object, DocumentOuputDTO, DocumentListFilterVM, DocumentOuputDTO>
    {
        Task<AttachmentVM> GetFileAsync(Guid id, CancellationToken cancellationToken);
        public Task<BoolResult> CreateAsync(DocumentInsertInputVM dto, CancellationToken cancellationToken);
        Task<BoolResult> CreateByCodeAsync(DocumentInsertInputByCodeVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<DocumentOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        Task<DocumentCodeOuputDTO?> GetByUsreIdAndCodeAsync(long usreId, int code, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, DocumentUpdateInputVM dto, CancellationToken cancellationToken);
        Task<UserFiles> GetUserImage(long UserId,Guid id, CancellationToken cancellationToken);
        public Task<ServiceResult<DocumentOuputDTOList>> GetByParams(DocumentListFilterVM model);

    }
}

