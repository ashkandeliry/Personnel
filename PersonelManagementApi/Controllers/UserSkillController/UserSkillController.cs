using GetWay.Share.Model;
using GetWay.Share.Model.Personel.Core.Model.UserSkill.Response;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models.SkillModels;
using PersonelManagement.Core.Service;
using Service.Api.Controllers;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserSkillController : BaseController//: GenericController<UserSkill, CreateUserSkillRequestDto, BoolResult, UpdateUserSkillRequestDto, BoolResult, object, BoolResult, object, PagedListUserSkillResponseDto, PagedListUserSkillRequestDto, PagedListUserSkillResponseDto>
    {
        private readonly IUserSkillService _service;
        public UserSkillController(IUserSkillService service) //: base(service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public  async Task<IActionResult> Create([FromBody] CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public  async Task<IActionResult> Update([FromRoute] long id, [FromBody] UpdateUserSkillRequestDto dto, CancellationToken cancellationToken)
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
        public  async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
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
        public  async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
       
        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] UserSkill_List_Input_Model dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
      
    }
}

