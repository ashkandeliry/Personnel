using CoreApiResponse;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Test;
using PersonelManagement.Core.Service;
using Service.Api.Controllers;
using static PersonelManagement.Core.Model.Position.PositionDapper;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class PositionController : GenericController<Position, PositionInsertInputVM, BoolResult, PositionUpdateInputVM, BoolResult, object, BoolResult, object, PositionOuputDTO, PositionListFilterVM, PositionOuputDTO>
    {
        private readonly IPositionService _service;
        public PositionController(IPositionService service) : base(service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] PositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] PositionUpdateInputVM dto, CancellationToken cancellationToken)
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
        [Route("GetByParams")]
        public async Task<IActionResult> GetByParams([FromQuery] Position_DTO dto)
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
        [Route("GetParentsByParams")]
        public async Task<IActionResult> GetParentsByParams([FromQuery] PositionParentUtil_Dto dto)
        {
            var result = await _service.GetParentsByParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("GetByWithoutParentParams")]
        public async Task<IActionResult> GetByWithoutParentParams([FromQuery] PositionWithoutParent_Dto dto)
        {
            var result = await _service.GetByWithoutParentParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("GetOrganizationDepartmentByParams")]
        public async Task<IActionResult> GetOrganizationDepartmentByParams([FromQuery] PositionDepartment_Dto dto)
        {
            var result = await _service.GetOrganizationDepartmentByParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("GetAllUperByParams")]
        public async Task<IActionResult> GetAllUperByParams([FromQuery] PositionAllUper_Dto dto)
        {
            var result = await _service.GetAllUperByPositionIdParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("GetAllLowerByParams")]
        public async Task<IActionResult> GetAllLowerByParams([FromQuery] PositionAllLower_Dto dto)
        {
            var result = await _service.GetAllLowerPositionsByParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("GetAllLowerInChartByParams")]
        public async Task<IActionResult> GetAllLowerInChartByParams([FromQuery] PositionAllLowerInChart_Dto dto)
        {
            var result = await _service.GetAllLowerPositionsInChartParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("GetAllLowerByPositionIdParams")]
        public async Task<IActionResult> GetAllLowerByPositionIdParams([FromQuery] PositionAllLowerById_Dto dto)
        {
            var result = await _service.GetAllLowerByPositionIdParams(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
      
        [HttpGet]
        [Route("GetAllLowerInChartByPositionIds")]
        public async Task<IActionResult> GetAllLowerInChartByPositionIds([FromQuery] PositionAllLowerByIdParam_Dto dto)
        {
            var firstParam = dto.firstParam.Adapt<PositionAllLowerParam_Dto>();
            var secondParam = dto.secondParam.Adapt<PositionAllLowerIds_Dto>();
            var result = await _service.GetAllLowerInChartByPositionIdsParams(firstParam,secondParam);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }
        [HttpGet]
        [Route("SearchPositionsParentsUtil")]
        public async Task<IActionResult> SearchPositionsParentsUtil([FromQuery] PositionSearch_Dto dto)
        {
            var result = await _service.SearchPositionsParentsUtil(dto);
            if (result.isSuccessful)
            {
                if (result.data == null)
                    return NotFound();
                return Ok(result.data);
            }
            return BadRequest(result.errorMessage);
        }

        //[HttpGet]
        //[Route("GetDisplayNameOrRoleName")]//TODO
        //public async Task<IActionResult> GetDisplayNameOrRoleName([FromQuery] string displayName, [FromQuery] int pageIndex, [FromQuery] int pageSize, CancellationToken cancellationToken)
        //{
        //    var result = await _service.GetDisplayNameOrRoleName(displayName,pageIndex,pageSize, cancellationToken);
        //    if (result == null) return NotFound(SystemGeneralMessage.NotFound);
        //    return Ok(result);
        //}
    }
}

