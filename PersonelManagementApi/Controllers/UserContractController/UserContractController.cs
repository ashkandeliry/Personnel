using GetWay.Share.Model;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Service;
using GetWay.Share.Model.GeneralModels;
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserContractController : BaseController
    {
        private readonly IUserContractService _service;
        public UserContractController(IUserContractService service) 
        {
            _service = service;
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] UsersContractListFilterVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

