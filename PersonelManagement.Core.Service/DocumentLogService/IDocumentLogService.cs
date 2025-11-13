using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
namespace PersonelManagement.Core.Service
{
	public interface IDocumentLogService : IService<DocumentLog,DocumentLogInsertInputVM,BoolResult,DocumentLogUpdateInputVM,BoolResult,object,BoolResult,object,DocumentLogOuputDTO,DocumentLogListFilterVM,DocumentLogOuputDTO>
	{
        public Task CreateAsync(Document dto, CancellationToken cancellationToken);
    }
}

