using GetWay.Share.Model;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using System.Threading;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class PositionController : BaseController
    {
        private readonly IPositionService _service;
        public PositionController(IPositionService service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] PositionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PositionUpdateInputVM dto, CancellationToken cancellationToken)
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
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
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
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetByParams")]
        public async Task<IActionResult> GetByParams([FromQuery] PositionGetByParam_DTO dto)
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

        [HttpPost]
        [Route("GetUsersByPositionId/{type}")]
        public async Task<IActionResult> GetUsersByPositionId([FromRoute] PersonnelBySectionSplitor type, CancellationToken cancellationToken)
        {
            var result = await _service.GetPersonnelBySection(type, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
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
            var result = await _service.GetPositionsWithoutValidParent(dto);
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
        public async Task<IActionResult> GetPositionAndDescendants([FromQuery] PositionAllLower_Dto dto)
        {
            var result = await _service.GetPositionAndDescendants(dto);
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
        public async Task<IActionResult> GetPositionDescendantsByParentId([FromQuery] PositionAllLowerInChart_Dto dto)
        {
            var result = await _service.GetPositionDescendantsByParentId(dto);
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
        public async Task<IActionResult> GetDescendantsByPositionId([FromQuery] PositionAllLowerById_Dto dto)
        {
            var result = await _service.GetDescendantsByPositionId(dto);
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
        public async Task<IActionResult> GetDescendantsByPositionIds([FromQuery] PositionAllLowerByIdInputVm dto)
        {
            var firstParam = dto.firstParamDto.Adapt<PositionAllLowerParamDto>();
            var secondParam = dto.secondParamDto.Adapt<PositionAllLowerIdsDto>();
            var result = await _service.GetDescendantsByPositionIds(firstParam,secondParam);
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
        public async Task<IActionResult> SearchPositionsParentsUtil([FromQuery] PositionSearchDto dto)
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

    }
}

