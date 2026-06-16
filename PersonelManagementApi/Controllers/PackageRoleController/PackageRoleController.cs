using Microsoft.AspNetCore.Mvc;
using HRBoxLibrary.Helper.Models;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using HRBoxLibrary.Helper.Enum;
using GetWay.Share.Model;
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class PackageRoleController : BaseController
    {
        private readonly IPackageRoleService _service;
        public PackageRoleController(IPackageRoleService service) 
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public  async Task<IActionResult> Create([FromBody] PackageRoleInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public  async Task<IActionResult> Update([FromRoute] long id, [FromBody] PackageRoleUpdateInputVM dto, CancellationToken cancellationToken)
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
        public  async Task<IActionResult> PagedList([FromQuery] PackageRoleListFilterVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

