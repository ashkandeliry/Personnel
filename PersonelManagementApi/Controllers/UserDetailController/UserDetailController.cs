using Microsoft.AspNetCore.Mvc;
using CoreApiResponse;
using HRBoxLibrary.Helper.Models;
using Service.Api.Controllers;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using System.Threading.Tasks;
using Messaging.Core.Model;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserDetailController : GenericController<UserDetail, UserDetailInsertInputVM, BoolResult, UserDetailUpdateInputVM, BoolResult, object, BoolResult, object, UserDetailOuputDTO, UserDetailListFilterVM, UserDetailOuputDTO>
    {
        private readonly IUserDetailService _service;
        public UserDetailController(IUserDetailService service) : base(service)
        {
            _service = service;
        }

        [NonAction]
        public override Task<IActionResult> Create([FromBody] UserDetailInsertInputVM dto, CancellationToken cancellationToken)
        {
            return base.Create(dto, cancellationToken);
        }
        [NonAction]
        public override Task<IActionResult> PagedList([FromQuery] UserDetailListFilterVM dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            return base.PagedList(dto, pageSize, pageIndex, cancellationToken);
        }
        [NonAction]
        public override Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            return base.Delete(id, cancellationToken);
        }
        [NonAction]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserDetailUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [NonAction]
        public override async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetAllEmployee")]
        public async Task<IActionResult> GetAllEmployee([FromQuery] string? name, [FromQuery] string? states,CancellationToken cancellationToken)
        {
            var result = await _service.GetAllEmployee(states,name, cancellationToken);
            return Ok(result);
        }
    }
}

