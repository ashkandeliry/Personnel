using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Enum;
using Microsoft.AspNetCore.Mvc;
using Service.Api.Controllers;
using PersonelManagement.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using GetWay.Share.Model;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserJobController : GenericController<UserJob, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobListOuputDTO>
    {
        private readonly IUserJobService _service;
        public UserJobController(IUserJobService service) : base(service)
        {
            _service = service;
        }

        [HttpPost, Route("")]
        public override async Task<IActionResult> Create([FromBody] UserJobInsertInputVM model, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(model, cancellationToken);
            return Ok(result);
        }

        [HttpPut, Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserJobUpdateInputVM model, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet, Route("{id}")]
        public override async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpDelete, Route("{id}")]
        public override async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet, Route("List")]
        public override async Task<IActionResult> PagedList([FromQuery] UserJobListFilterVM dto, int? pageIndex, int? pageSize, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageIndex, pageSize, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }
}

