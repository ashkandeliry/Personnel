using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserSkillController : BaseController
    {
        private readonly IUserSkillService _service;
        public UserSkillController(IUserSkillService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] CreateUserSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return HandleResult(result);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> GetByParam([FromQuery] UserSkillListFilterVm dto)
        {
            var result = await _service.GetByParams(dto);
            return HandleResult(result);
        }


        [HttpDelete, Route("IndexRemove")]
        public async Task<IActionResult> IndexRemove(CancellationToken cancellationToken)
        {
            var result = await _service.IndexRemove();
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPost, Route("Reindex")]
        public async Task<IActionResult> Reindex(CancellationToken cancellationToken)
        {
            var result = await _service.Reindex(cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }


    }
}

