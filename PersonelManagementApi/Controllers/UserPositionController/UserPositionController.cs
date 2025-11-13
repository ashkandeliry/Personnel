using CoreApiResponse;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Api.Controllers;
using static PersonelManagement.Core.Model.Position.PositionDapper;
using static PersonelManagement.Core.Model.UserPosition.UserPositionDapper;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserPositionController : GenericController<UserPosition, UserPositionInsertInputVM, BoolResult, UserPositionUpdateInputVM, BoolResult, object, BoolResult, object, UserPositionOuputDTO, UserPositionListFilterVM, UserPositionOuputDTO>
    {
        private readonly IUserPositionService _service;
        private readonly IPositionService _positionService;
        public UserPositionController(IUserPositionService service, IPositionService positionService) : base(service)
        {
            _service = service;
            _positionService = positionService;
        }


        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] UserPositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserPositionUpdateInputVM dto, CancellationToken cancellationToken)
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

        //TODO Add Gateway
        [HttpGet]
        [Route("UserOganizationDepartmentPersonnel/{id}")]
        public async Task<IActionResult> UserOganizationDepartmentPersonnel([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _positionService.UserOganizationDepartmentPersonnelAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetByParams")]
        public async Task<IActionResult> GetByParams([FromQuery] UserPosition_DTO dto)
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

        [HttpGet]
        [Route("FirstBossinChart")]
        public async Task<IActionResult> GetFirstBossinChart([FromQuery] PositionFirstBoss_Dto dto)
        {
            var result = await _service.GetFirstBossinChart(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }

        [HttpGet]
        [Route("UserOganizationDepartment")]
        public async Task<IActionResult> PagedUserOganizationDepartment([FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.UserOganizationDepartmentAsync(pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("PersonInPosition/{positionId}")]
        public async Task<IActionResult> GetPersonInPosition([FromRoute] long positionId, CancellationToken cancellationToken)
        {
            var result = await _service.GetPersonInPosition(positionId, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }
}

