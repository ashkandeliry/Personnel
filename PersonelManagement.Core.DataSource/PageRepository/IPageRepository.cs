using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;


namespace PersonelManagement.Core.DataSource
{
    public interface IPageRepository : IRepository<Page>
    {
        Task<PagedResult<Page>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken);
        Task<List<Page>> GetByIds(List<long> ids, CancellationToken cancellationToken);
        
    }
}
