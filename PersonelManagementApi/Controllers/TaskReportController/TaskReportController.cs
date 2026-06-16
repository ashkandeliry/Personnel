using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Service;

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
        public async Task<IActionResult> PagedList([FromQuery] PaginationVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

