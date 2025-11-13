using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Service
{
    public interface IElasticSearchService<T> where T : class
    {
        Task IndexAsync(T entity, string id);
        Task BulkIndexAsync(IEnumerable<T> entities);
        Task<T?> GetByIdAsync(string id);
        Task DeleteAsync(string id);
        Task<bool> ExistAsync(string id);
        //Task UpdateAsync(T entity, string id); 
        Task<IEnumerable<T>> SearchAsync(Func<SearchRequestDescriptor<T>, SearchRequestDescriptor<T>> searchDescriptor, int page = 1, int pageSize = 10);
        Task<IEnumerable<T>> SearchAsync(Func<SearchRequestDescriptor<T>, SearchRequestDescriptor<T>> searchDescriptor);
        Task<long> CountAsync(Func<SearchRequestDescriptor<T>, SearchRequestDescriptor<T>> searchDescriptor);
        Task EnsureIndexAsync(string indexName = null);

    }
}
