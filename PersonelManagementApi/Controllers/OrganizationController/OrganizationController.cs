using Microsoft.AspNetCore.Mvc;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service; 
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class OrganizationController : BaseController 
    {
        private readonly IOrganizationService _service;
        public OrganizationController(IOrganizationService service) 
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public  async Task<IActionResult> Create([FromBody] OrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public  async Task<IActionResult> Update([FromRoute] int id, [FromBody] OrganizationUpdateInputVM dto, CancellationToken cancellationToken)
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
        public  async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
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
        public  async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("List")]
        public  async Task<IActionResult> GetByParam([FromQuery] OrganizationListFilterVM dto)
        {
            var result = await _service.GetByParams(dto);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpDelete, Route("IndexRemove")]
        public async Task<IActionResult> IndexRemove(CancellationToken cancellationToken)
        {
            var result = await _service.IndexRemove();
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

    }
}

