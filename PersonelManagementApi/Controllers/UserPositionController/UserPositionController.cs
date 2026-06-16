using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Service;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserPositionController : BaseController
    {
        private readonly IUserPositionService _service;
        private readonly IPositionService _positionService;
        public UserPositionController(IUserPositionService service, IPositionService positionService) 
        {
            _service = service;
            _positionService = positionService;
        }


        [HttpPost]
        [Route("")]
        public  async Task<IActionResult> Create([FromBody] UserPositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public  async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserPositionUpdateInputVM dto, CancellationToken cancellationToken)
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

        //TODO Add Gateway
        [HttpGet]
        [Route("UserOganizationDepartmentPersonnel/{id}")]
        public async Task<IActionResult> UserOganizationDepartmentPersonnel([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _positionService.GetAsync(id, cancellationToken);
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
        public async Task<IActionResult> GetFirstBossinChart([FromQuery] PositionFirstBossDto dto)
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
        public async Task<IActionResult> PagedUserOganizationDepartment([FromQuery] PaginationVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UserOganizationDepartmentAsync(dto, cancellationToken);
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

