using GetWay.Share.Model;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Api.Controllers;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class SkillController : GenericController<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>
    {
        private readonly ISkillService _service;
        public SkillController(ISkillService service) : base(service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] CreateSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UpdateSkillRequestDto dto, CancellationToken cancellationToken)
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

        [HttpGet]
        [Route("List")]
        public override async Task<IActionResult> PagedList([FromQuery] PagedListSkillRequestDto dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("ListByParentIdAndType")]
        public async Task<IActionResult> ListByParentIdAndType([FromQuery] long parentId, [FromQuery] int type, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListByParentIdAndType(parentId, type, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("RootListByType")]
        public async Task<IActionResult> RootListByType([FromQuery] int type, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.RootListByType(type, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

