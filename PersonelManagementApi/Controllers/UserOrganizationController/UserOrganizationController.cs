using GetWay.Share.Model.GeneralModels;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    [Route("api/v1/UserOrganization")]
    public class UserOrganizationController : BaseController
    {
        private readonly IUserOrganizationService _service;
        public UserOrganizationController(IUserOrganizationService service) 
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public  async Task<IActionResult> Create([FromBody] UserOrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public  async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserOrganizationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync((int)id, dto, cancellationToken);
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
        public async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetByUserId/{userId}")]
        public async Task<IActionResult> ListByUserIdAsync(long userId, CancellationToken cancellationToken)
        {
            var result = await _service.ListByUserIdAsync(userId, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> GetByParam([FromQuery] UserOrganizationListFilterVm dto)
        {
            var result = await _service.GetByParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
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

