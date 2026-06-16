using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Service;

namespace PersonelManagement.Domain
{
    public class ElasticSearchService : IElasticSearchService
    {
        private readonly IElasticService _elasticService;
        public ElasticSearchService(IElasticService elasticService)
        {
            _elasticService = elasticService;
        }
        public async Task<BoolResult> DeleteAllIndicesAsync()
        {
            BoolResult result = new BoolResult();
            try
            {
                await _elasticService.DeleteAllIndicesAsync();
                return new BoolResult { Data = true, Message = "عملیات با موفقیت انجام شد" };
            }
            catch (Exception e)
            {
                return new BoolResult { Data = false, Message = "خطا در حذف اطلاعات دیتابیس الستیکس" };
            }
        }

        public Task<BoolResult> IndexRemove()
        {
            throw new NotImplementedException();
        }

        public Task<BoolResult> Reindex(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
