using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper.Utilities;
using ProjectManagement.Core.Model;
namespace PersonelManagement.Core.Service
{
    public interface ITaskReportService
    {
        public Task<PagedResult<TaskReportOnPersonnelListDTO>> ListAsync(PaginationVM dto, CancellationToken cancellationToken);
    }
}

