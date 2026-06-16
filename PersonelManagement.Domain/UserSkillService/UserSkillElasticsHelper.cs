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
using PersonelManagement.Core.Service;

namespace PersonelManagement.Domain
{
    public class UserSkillElasticsHelper
    {
        private readonly IGenericElasticService<ElasticUserSkill> _elasticSearch;
        private readonly IRequestLanguage _requestLanguage;
        private readonly ISkillService _skillService;
        private readonly IUserSkillRepository _userSkillRepository;
        public UserSkillElasticsHelper(IGenericElasticService<ElasticUserSkill> elasticSearch, IRequestLanguage requestLanguage, ISkillService skillService, IUserSkillRepository userSkillRepository)
        {
            _elasticSearch = elasticSearch;
            _requestLanguage = requestLanguage;
            _skillService = skillService;
            _userSkillRepository = userSkillRepository;
        }

        public async Task<ElasticSearch_Response_Model<ElasticUserSkill>> ElasticFilter(UserSkillListFilterVm model, int PageIndex, int PageSize)
        {
            var filters = new List<Action<QueryDescriptor<ElasticUserSkill>>>();

            if (model.UserId.HasValue)
                filters.Add(p => p.Term(t => t.Field(f => f.UserId).Value(model.UserId.Value))
                );

            //if (model.Id.HasValue)
            //    filters.Add(p => p.Term(t => t.Field(f => f.Id).Value(model.Id.Value))
            //    );

            //if (model.SkillId.HasValue)
            //    filters.Add(p =>
            //        p.Term(t => t.Field(f => f.SkillId).Value(model.SkillId.Value))
            //    );

            if (model.Type.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.Type).Value(model.Type.Value))
                );

            if (!string.IsNullOrWhiteSpace(model.Title))
                filters.Add(p =>
                    p.Match(m => m.Field(f => f.Title).Query(model.Title))
                );

            if (model.Grade.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.Grade).Value(model.Grade.Value))
                );

            if (model.IsHardSkill.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.IsHardSkill).Value(model.IsHardSkill.Value))
                );

            if (model.IsSoftSkill.HasValue)
                filters.Add(p =>
                    p.Term(t => t.Field(f => f.IsSoftSkill).Value(model.IsSoftSkill.Value))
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
        public async Task ElasticIndexer(UserSkill data, CancellationToken cancellationToken)
        {
            data.User = null;
            var skill = await _skillService.GetAsync(data.SkillId, cancellationToken);

            var elasticObj = data.Adapt<ElasticUserSkill>();
            elasticObj.Title = LanguageManager.FilterByLanguage(skill.Title, _requestLanguage.Language).data;
            elasticObj.Type = skill.SkillType;
            elasticObj.FileId = skill.FileId;
            await _elasticSearch.UpsertAsync(
                 elasticObj,
                 data.Id.ToString()
             );
        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
        {
            var data = await _userSkillRepository.GetAllForElasticsAsync(cancellationToken);
            var mappData = data.Adapt<List<ElasticUserSkill>>();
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
