using Microsoft.AspNetCore.Mvc;
using CoreApiResponse;
using HRBoxLibrary.Helper.Models;
using Service.Api.Controllers;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserHealthRecordController : GenericController<UserHealthRecord, UsersHealthInsertInputVM, BoolResult, UsersHealthUpdateInputVM, BoolResult, object, BoolResult, object, UsersHealthOuputDTO, UsersHealthListFilterVM, UsersHealthOuputDTO>
    {
        private readonly IUserHealthService _service;
        public UserHealthRecordController(IUserHealthService service) : base(service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] UsersHealthInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpGet]
        [Route("List")]
        public override async Task<IActionResult> PagedList([FromQuery] UsersHealthListFilterVM dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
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
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UsersHealthUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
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
    }
}

