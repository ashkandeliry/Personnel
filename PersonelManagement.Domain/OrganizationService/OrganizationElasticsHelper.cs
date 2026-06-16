using Elastic.Clients.Elasticsearch.QueryDsl;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Elastics.Model;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using Mapster;
using MultiLanguage.Helper;
using Newtonsoft.Json;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;

namespace PersonelManagement.Domain
{
    public class OrganizationElasticsHelper
    {
        private readonly IGenericElasticService<OrganizationElasticVm> _elasticSearch;
        private readonly IOrganizationRepository _OrganizationRepository;
        public OrganizationElasticsHelper(IGenericElasticService<OrganizationElasticVm> elasticSearch, IOrganizationRepository organizationRepository)
        {
            _elasticSearch = elasticSearch;
            _OrganizationRepository = organizationRepository;
        }

        public async Task ElasticIndexer(OrganizationElasticVm data, IRequestLanguage requestLanguage, CancellationToken cancellationToken)
        {
            data.Name = LanguageManager.FilterByLanguage(data.Name, requestLanguage.Language).data;
            data.Description = LanguageManager.FilterByLanguage(data.Description, requestLanguage.Language).data;
            data.BusinessField = LanguageManager.FilterByLanguage(data.BusinessField, requestLanguage.Language).data;
            data.Language = requestLanguage.Language;
            await _elasticSearch.UpsertAsync(
                 data,
                 data.Id.ToString()
             );
        }

        public async Task<ElasticSearch_Response_Model<OrganizationElasticVm>> ElasticFilter(OrganizationListFilterVM model, IRequestLanguage requestLanguage, int PageIndex, int PageSize)
        {
            var filters = new List<Action<QueryDescriptor<OrganizationElasticVm>>>();


            if (model.EmployeeCount.HasValue)
            {
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.EmployeeCount)
                    .Value(model.EmployeeCount.Value)));
            }

            if (!string.IsNullOrWhiteSpace(model.BusinessField))
            {
                filters.Add(q => q
                .MatchPhrasePrefix(m => m
                    .Field(f => f.BusinessField)
                    .Query(model.BusinessField)
                )
            );

            }

            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                filters.Add(q => q
                                .MatchPhrasePrefix(m => m
                                    .Field(f => f.Name)
                                    .Query(model.Name)
                                )
                            );
            }

            var res = await _elasticSearch.FilterDataAsync(
                                                            s => s.ElasticWhere(filters.ToArray()),
                                                            s => s
                                                                .From((PageIndex - 1) * PageSize)
                                                                .Size(PageSize)
                                                                .ElasticWhere(filters.ToArray()),
                                                            PageIndex,
                                                            PageSize
                                                        );

            if (!res.isSuccessful || res.Data == null)
            {
                return new ElasticSearch_Response_Model<OrganizationElasticVm>
                {
                    isSuccessful = false,
                    Data = Enumerable.Empty<OrganizationElasticVm>(),
                    TotalCount = 0
                };
            }

            var filteredData = res.Data
                .Where(x => x.Language == requestLanguage.Language)
                .ToList();

            return new ElasticSearch_Response_Model<OrganizationElasticVm>
            {
                isSuccessful = true,
                Data = filteredData,
                TotalCount = filteredData.Count
            };

        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
        {
            var data = await _OrganizationRepository.GetAllForElasticsAsync(cancellationToken);
            var mappData = data.Adapt<List<OrganizationElasticVm>>();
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
