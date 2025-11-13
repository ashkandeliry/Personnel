using CoreApiResponse;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Api.Controllers;
using static PersonelManagement.Core.Model.UserOrganization.UserOrganizationDapper;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserOrganizationController : GenericController<UserOrganization, UserOrganizationInsertInputVM, BoolResult, UserOrganizationUpdateInputVM, BoolResult, object, BoolResult, object, UserOrganizationOuputDTO, UserOrganizationListFilterVM, UserOrganizationListOuputDTO>
    {
        private readonly IUserOrganizationService _service;
        public UserOrganizationController(IUserOrganizationService service) : base(service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] UserOrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserOrganizationUpdateInputVM dto, CancellationToken cancellationToken)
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
        [Route("GetByParam")]
        public async Task<IActionResult> PagedList([FromQuery] UserOrganization_Dto dto)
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
      
    }
}

