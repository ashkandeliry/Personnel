using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IDocumentTypeLogService : IService<DocumentTypeLog,DocumentTypeLogInsertInputVM,BoolResult,DocumentTypeLogUpdateInputVM,BoolResult,object,BoolResult,object,DocumentTypeLogOuputDTO,DocumentTypeLogListFilterVM,DocumentTypeLogOuputDTO>
	{
        public Task CreateAsync(DocumentType dto, CancellationToken cancellationToken);

    }
}

