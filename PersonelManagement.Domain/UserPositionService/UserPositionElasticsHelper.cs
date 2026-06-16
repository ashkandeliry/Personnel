using Elastic.Clients.Elasticsearch.QueryDsl;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Elastics.Model;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using Mapster;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;

namespace PersonelManagement.Domain
{
    public class UserPositionElasticsHelper
    {
        private readonly IGenericElasticService<UserPositionElastics> _elasticSearch;
        private readonly IUserPositionRepository _userPositionRepository;
        private readonly IPositionRepository _positionRepository;
        public UserPositionElasticsHelper(IGenericElasticService<UserPositionElastics> elasticSearch, IUserPositionRepository userPositionRepository, IPositionRepository positionRepository)
        {
            _elasticSearch = elasticSearch;
            _userPositionRepository = userPositionRepository;
            _positionRepository = positionRepository;
        }


        public async Task ElasticIndexer(UserPositionElastics data, CancellationToken cancellationToken)
        {
            var getPosition = await _positionRepository.GetByIdAsync(cancellationToken, data.PositionId);
            data.Type = getPosition.Type;
            data.Name = getPosition.Name;
            await _elasticSearch.UpsertAsync(
                 data,
                 data.Id.ToString()
             );
        }


        public async Task<ElasticSearch_Response_Model<UserPositionElastics>> ElasticFilter(UserPosition_DTO model, int PageIndex, int PageSize)
        {
            var filters = new List<Action<QueryDescriptor<UserPositionElastics>>>();

            if (model.positionId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.PositionId)
                    .Value(model.positionId.Value))
                );

            if (model.type.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.Type)
                    .Value(model.type.Value))
                );

            if (model.userId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.UserId)
                    .Value(model.userId.Value))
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


        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
        {
            var data = await _userPositionRepository.GetAllForElasticsAsync(cancellationToken);
            var getPosition = await _positionRepository.GetAllAsync(cancellationToken);
            var mappData = data.Adapt<List<UserPositionElastics>>();
            foreach (var item in mappData)
            {
                var position = getPosition.Where(w => w.Id == item.PositionId).FirstOrDefault();
                if (position != null)
                {
                    item.Type = position.Type;
                    item.Name = position.Name;
                }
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
