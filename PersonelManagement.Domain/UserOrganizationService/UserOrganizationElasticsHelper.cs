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

namespace PersonelManagement.Domain
{
    public class UserOrganizationElasticsHelper
    {
        private readonly IGenericElasticService<UserOrganizationElasticVm> _elasticSearch;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserRepository _userRepository;
        public UserOrganizationElasticsHelper(IGenericElasticService<UserOrganizationElasticVm> elasticSearch, IUserOrganizationRepository userOrganizationRepository, IOrganizationRepository organizationRepository, IUserRepository userRepository)
        {
            _elasticSearch = elasticSearch;
            _userOrganizationRepository = userOrganizationRepository;
            _organizationRepository = organizationRepository;
            _userRepository = userRepository;
        }

        public async Task ElasticIndexer(UserOrganizationElasticVm data, IRequestLanguage requestLanguage, CancellationToken cancellationToken)
        {
            var getOrg = await _organizationRepository.GetByIdAsync(cancellationToken, data.OrganizationId);
            var getUser = await _userRepository.GetByIdAsync(cancellationToken, data.UserId);

            data.CompanyName = LanguageManager.FilterByLanguage(getOrg.Name, requestLanguage.Language).data;
            data.Mobile = getUser.Mobile;
            await _elasticSearch.UpsertAsync(
                 data,
                 data.Id.ToString()
             );
        }

        public async Task<ElasticSearch_Response_Model<UserOrganizationElasticVm>> ElasticFilter(UserOrganizationListFilterVm model, IRequestLanguage requestLanguage, int PageIndex, int PageSize)
        {
            var filters = new List<Action<QueryDescriptor<UserOrganizationElasticVm>>>();

            if (model.OrganizationId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.OrganizationId).Value(model.OrganizationId.Value))
                );


            if (model.isAdmin.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.IsAdmin).Value(model.isAdmin.Value))
                );

            if (model.ExpirationDate.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.ExpirationDate).Value(model.ExpirationDate.Value.ToString()))
                );

            if (model.ExtraGrade.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.ExtraGrade).Value(model.ExtraGrade.Value))
                );

            if (model.ExtraGradeExpiration.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.ExtraGradeExpiration).Value(model.ExtraGradeExpiration.Value.ToString()))
                );

            if (model.MaximumFloatingGrade.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.MaximumFloatingGrade).Value(model.MaximumFloatingGrade.Value))
                );

            if (model.OrganizationScaleId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.OrganizationScaleId).Value(model.OrganizationScaleId.Value))
                );

            if (model.OrganizationScaleId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.OrganizationScaleId).Value(model.OrganizationScaleId.Value))
                );


            if (model.JobSimilarityScore.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.JobSimilarityScore)
                    .Value(model.JobSimilarityScore.Value))
                );

            if (model.OrganizationSizeScore.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.OrganizationSizeScore)
                    .Value(model.OrganizationSizeScore.Value))
                );

            if (model.RemainingLeave.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.RemainingLeave)
                    .Value(model.RemainingLeave.Value))
                );

            if (model.DefaultOrganizationId.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.DefaultOrganizationId)
                    .Value(model.DefaultOrganizationId.Value))
                );

            if (!string.IsNullOrWhiteSpace(model.InsuranceId))
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.InsuranceId)
                    .Value(model.InsuranceId))
                );

            if (!string.IsNullOrWhiteSpace(model.mobile))
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.Mobile)
                    .Value(model.mobile))
                );

            if (model.userId.HasValue)
            {
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.UserId).Value(model.userId.Value)));
            }

            if (!string.IsNullOrWhiteSpace(model.CompanyName))
            {
                filters.Add(q => q
                    .MatchPhrasePrefix(m => m
                        .Field(f => f.CompanyName)
                        .Query(model.CompanyName)
                    )
                );
            }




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
            var getOrg = await _organizationRepository.GetAllAsync(cancellationToken);
            var getUser = await _userRepository.GetAllAsync(cancellationToken);
            var data = await _userOrganizationRepository.GetAllForElasticsAsync(cancellationToken);
            var mappData = data.Adapt<List<UserOrganizationElasticVm>>();
            foreach (var item in mappData)
            {
                var org = getOrg.Where(w => w.Id == item.OrganizationId).FirstOrDefault();
                if (org != null)
                {
                    item.CompanyName = org.Name;
                }

                var user = getUser.Where(w => w.UserId == item.UserId).FirstOrDefault();
                if (user != null)
                {
                    item.Mobile = user.Mobile;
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
