using Elastic.Clients.Elasticsearch;
using PersonelManagement.Core.Service;

namespace Service.Domain
{
    public class ElasticSearchService<T> : IElasticSearchService<T> where T : class
    {
        private readonly ElasticsearchClient _client;
        private readonly string _index;
        public ElasticSearchService(ElasticsearchClient client)
        {
            _client = client;
            _index = typeof(T).Name.ToLowerInvariant();
        }
        public async Task IndexAsync(T entity, string id)
        {
            var res = await _client.IndexAsync(entity, i =>
               i.Index(_index).Id(id)
               );
        }
        public async Task BulkIndexAsync(IEnumerable<T> entities)
        {

            var bulk = new Elastic.Clients.Elasticsearch.BulkRequest(_index)
            {
                Operations = new List<Elastic.Clients.Elasticsearch.Core.Bulk.IBulkOperation>()
            };
            foreach (var entity in entities)
            {
                bulk.Operations.Add(new Elastic.Clients.Elasticsearch.Core.Bulk.BulkIndexOperation<T>(entity));
            }
            await _client.BulkAsync(bulk);

        }
        public async Task<T?> GetByIdAsync(string id)
        {
            var result = await _client.GetAsync<T?>(id, g => g.Index(_index));
            return result.Found ? result.Source : null;
        }

        public async Task DeleteAsync(string id)
        {
            await _client.DeleteAsync<T>(id, d => d.Index(_index));
        }
        public async Task<bool> ExistAsync(string id)
        {
            var response = await _client.ExistsAsync<T>(id, e => e.Index(_index));
            return response.Exists;
        }
        //public async Task UpdateAsync(T entity, string id)
        //{
        //     await _client.UpdateAsync<T,T>(id,u=>u
        //     .Index(_index)
        //     .doc
        //     );
        //}
        public async Task<IEnumerable<T>> SearchAsync(Func<SearchRequestDescriptor<T>, SearchRequestDescriptor<T>> searchDescriptor)
        {

            var response = await _client.SearchAsync<T>(s => searchDescriptor(s
            .Index(_index))
            );
            return response.Documents.ToList();
        }
        public async Task<IEnumerable<T>> SearchAsync(Func<SearchRequestDescriptor<T>, SearchRequestDescriptor<T>> searchDescriptor, int page = 1, int pageSize = 10)
        {
            var from = (page - 1) * pageSize;
            var response = await _client.SearchAsync<T>(s => searchDescriptor(s
            .Index(_index)
            .From(from)
            .Size(pageSize)
            )
            );
            return response.Documents.ToList();
        }
        public async Task<long> CountAsync(Func<SearchRequestDescriptor<T>, SearchRequestDescriptor<T>> searchDescriptor)
        {
            var response = await _client.SearchAsync<T>(s => searchDescriptor(s
            .Index(_index))
            );
            return response.Documents.Count;
        }
        public async Task EnsureIndexAsync(string indexName = null)
        {
            var index = indexName ?? _index;

            var exist = await _client.Indices.ExistsAsync(index);
            if (!exist.Exists)
                await _client.Indices.CreateAsync(index);
        }





    }

}
