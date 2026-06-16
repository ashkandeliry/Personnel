using Microsoft.AspNetCore.Mvc;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserAccessLevelController : BaseController
    {
        private readonly IUserAccessLevelService _service;
        public UserAccessLevelController(IUserAccessLevelService service) 
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] UserAccessLevelInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public  async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserAccessLevelUpdateInputVM dto, CancellationToken cancellationToken)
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
        public  async Task<IActionResult> PagedList([FromQuery] UserAccessLevelListFilterVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }


    }
}

