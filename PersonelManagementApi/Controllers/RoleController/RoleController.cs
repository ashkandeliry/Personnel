using Microsoft.AspNetCore.Mvc;
using CoreApiResponse;
using HRBoxLibrary.Helper.Models;
using Service.Api.Controllers;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using BaseInfo.Core.Model;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class RoleController : GenericController<Role, RoleInsertInputVM, BoolResult, RoleUpdateInputVM, BoolResult, object, BoolResult, object, RoleOuputDTO, RoleListFilterVM, RoleOuputDTO>
    {
        private readonly IRoleService _service;
        public RoleController(IRoleService service) : base(service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] RoleInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] RoleUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpDelete]
        [Route("{id}")]
        public override async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpGet]
        [Route("{id}")]
        public override async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        //[HttpGet]
        //[Route("List")]
        //public override async Task<IActionResult> PagedList([FromQuery] RoleListFilterVM dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        //{
        //    var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
        //    if (result == null)
        //        return NotFound(SystemGeneralMessage.NotFound);
        //    return Ok(result);
        //}

        //[HttpGet]
        //[Route("GetRoutList")]
        //public async Task<IActionResult> GetRoutList(CancellationToken cancellationToken)
        //{
        //    var result = await _service.GetRouteListAsynce(cancellationToken);
        //    if(result == null)
        //        return NotFound(SystemGeneralMessage.NotFound);
        //    return Ok(result);
        //}

    }
}

