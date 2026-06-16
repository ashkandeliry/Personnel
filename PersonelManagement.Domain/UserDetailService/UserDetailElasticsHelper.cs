using Elastic.Clients.Elasticsearch.QueryDsl;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Elastics.Model;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using Mapster;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;

namespace PersonelManagement.Domain
{
    public class UserDetailElasticsHelper
    {
        private readonly IGenericElasticService<UserDetail> _elasticSearch;
        private readonly IUserDetailRepository _userDetailRepository;
        public UserDetailElasticsHelper(IGenericElasticService<UserDetail> elasticSearch, IUserDetailRepository userDetailRepository)
        {
            _elasticSearch = elasticSearch;
            _userDetailRepository = userDetailRepository;
        }

        public async Task ElasticIndexer(UserDetail data,IRequestLanguage _requestLanguage, CancellationToken cancellationToken)
        {
            data.User = null;
            data.Biography = LanguageManager.FilterByLanguage(data.Biography, _requestLanguage.Language).data;
            await _elasticSearch.UpsertAsync(
                 data,
                 data.Id.ToString()
             );
        }
        public async Task<IEnumerable<UserDetail>> ElasticFilter(ElasticUserDetailFilterVM model)
        {
            var filters = new List<Action<QueryDescriptor<UserDetail>>>();

            if (model.UserId.HasValue)
            {
                filters.Add(p => p.Term(t =>
                    t.Field(f => f.UserId).Value(model.UserId.Value)
                ));
            }

            if (model.Id.HasValue)
            {
                filters.Add(p => p.Term(t =>
                    t.Field(f => f.Id).Value(model.Id.Value)
                ));
            }

            var result = await _elasticSearch.SearchAsync(s => s.ElasticWhere(filters.ToArray()));
            return result;
        }

        public async Task<BoolResult> Reindex(IRequestLanguage _requestLanguage, CancellationToken cancellationToken)
        {
            var data = await _userDetailRepository.GetAllForElasticsAsync(cancellationToken);
            var mappData = data.Adapt<List<UserDetail>>();
            foreach (var item in mappData)
            {
                item.Biography = LanguageManager.FilterByLanguage(item.Biography, _requestLanguage.Language).data;
            }
            var res = await _elasticSearch.BulkIndexAsync(mappData, x => x.Id.ToString());
            return res;
        }
        public async Task<BoolResult> IndexRemove()
        {
            var res = await _elasticSearch.DeleteEntityIndexesAsync();
            return res;
        }

    }
}
