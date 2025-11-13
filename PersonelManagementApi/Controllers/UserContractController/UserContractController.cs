using GetWay.Share.Model;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Service;
using BaseController = Service.Api.Controllers.BaseController;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserContractController : BaseController
    {
        private readonly IUserContractService _service;
        public UserContractController(IUserContractService service) //: base(service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] UsersContractListFilterVM dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

