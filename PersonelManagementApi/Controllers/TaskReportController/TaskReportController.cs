using GetWay.Share.Model;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Service;
using BaseController = Service.Api.Controllers.BaseController;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class TaskReportController : BaseController
    {
        private readonly ITaskReportService _service;
        public TaskReportController(ITaskReportService service) 
        {
            _service = service;
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

