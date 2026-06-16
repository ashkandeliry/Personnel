using GetWay.Share.Model.GeneralModels;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Service;
using GetWay.Share.Model.GeneralModels;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class ElasticSearchController : BaseController
    {
        private readonly IElasticSearchService _service;
        public ElasticSearchController(IElasticSearchService service)
        {
            _service = service;
        }


        [HttpDelete]
        [Route("")]
        public async Task<IActionResult> DeleteAllIndicesAsync()
        {
            var result = await _service.DeleteAllIndicesAsync();
            return HandleResult(result);
        }

    }
}

