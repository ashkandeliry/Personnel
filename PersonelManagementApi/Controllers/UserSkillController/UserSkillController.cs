using GetWay.Share.Model;
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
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
    public class UserSkillController : GenericController<UserSkill, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult, object, BoolResult, object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>
    {
        private readonly IUserSkillService _service;
        public UserSkillController(IUserSkillService service) : base(service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UpdateUserSkillRequestDto dto, CancellationToken cancellationToken)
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
        [Route("GetAllUserSkill")]
        public async Task<IActionResult> GetAllUserSkill([FromQuery] long userId, [FromQuery] int type, CancellationToken cancellationToken)
        {
            var result = await _service.GetAllUserSkillAsync(userId, type, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("List")]
        public override async Task<IActionResult> PagedList([FromQuery] PagedListUserSkillRequestDto dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("ListByPercent")]
        public async Task<IActionResult> ListByType([FromQuery] long userId, [FromQuery] int type, CancellationToken cancellationToken)
        {
            var result = await _service.SearchUserSkillByType(userId, type, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }
}

