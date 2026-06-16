using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Service
{
    public interface IElasticSearchService
    {
        Task<BoolResult> DeleteAllIndicesAsync();
        Task<BoolResult> IndexRemove();
        Task<BoolResult> Reindex(CancellationToken cancellationToken);
    }
}
