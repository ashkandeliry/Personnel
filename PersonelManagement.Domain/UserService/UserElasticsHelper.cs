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
    public class UserElasticsHelper
    {
        private readonly IGenericElasticService<User> _elasticSearch;
        private readonly IUserRepository _userRepository;
        public UserElasticsHelper(IGenericElasticService<User> elasticSearch, IUserRepository userRepository)
        {
            _elasticSearch = elasticSearch;
            _userRepository = userRepository;
        }

        public async Task ElasticIndexer(User data, IRequestLanguage _requestLanguage, CancellationToken cancellationToken)
        {
            data.UserDetails = null;
            data.FirstName = LanguageManager.FilterByLanguage(data.FirstName, _requestLanguage.Language).data;
            data.LastName = LanguageManager.FilterByLanguage(data.LastName, _requestLanguage.Language).data;
            await _elasticSearch.UpsertAsync(
                 data,
                 data.UserId.ToString()
             );
        }

        public async Task<ElasticSearch_Response_Model<User>> ElasticFilter(ElasticUserFilterVM model, int PageIndex, int PageSize)
        {
            var filters = new List<Action<QueryDescriptor<User>>>();

            if (!string.IsNullOrWhiteSpace(model.FirstName))
            {
                filters.Add(q => q
                    .MatchPhrasePrefix(m => m
                        .Field(f => f.FirstName)
                        .Query(model.FirstName)
                ));
            }


            if (!string.IsNullOrWhiteSpace(model.LastName))
            {
                filters.Add(q => q
                    .MatchPhrasePrefix(m => m
                        .Field(f => f.LastName)
                        .Query(model.LastName)
                ));
            }

            if (model.userId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.UserId).Value(model.userId.Value))
                );


            return await _elasticSearch.FilterDataAsync(
                                                           s => s.ElasticWhere(filters.ToArray()),
                                                           s => s
                                                               .From((PageIndex - 1) * PageSize)
                                                               .Size(PageSize)
                                                               .ElasticWhere(filters.ToArray()),
                                                           PageIndex,
                                                           PageSize
                                                        );
        }

        public async Task<BoolResult> Reindex(IRequestLanguage _requestLanguage,CancellationToken cancellationToken)
        {
            var data = await _userRepository.GetAllForElasticsAsync(cancellationToken);
            var mappData = data.Adapt<List<User>>();
            foreach (var item in mappData)
            {
                item.FirstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                item.LastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data;
            }
            var res = await _elasticSearch.BulkIndexAsync(mappData, x => x.UserId.ToString());
            return res;
        }
        public async Task<BoolResult> IndexRemove()
        {
            var res = await _elasticSearch.DeleteEntityIndexesAsync();
            return res;
        }

    }
}
