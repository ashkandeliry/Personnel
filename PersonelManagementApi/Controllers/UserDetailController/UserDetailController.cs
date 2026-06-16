
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model.PersonnelFinal;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserDetailController : BaseController
    {
        private readonly IUserDetailService _service;
        public UserDetailController(IUserDetailService service) 
        {
            _service = service;
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] UserDetailInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            return HandleResult(result);
        }


        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return HandleResult(result);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserDetailInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            return HandleResult(result);
        }

        //TODO Test **

        [HttpGet]
        [Route("GetByUserId/{id}")]
        public async Task<IActionResult> GetByUserIdAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByUserIdAsync(id, cancellationToken);
            return HandleResult(result);
        }

        //TODO Test **

        [HttpGet]
        [Route("SearchAllUserDetailRelationInChart")]
        public async Task<IActionResult> GetAllUserDetailRelationInChartAsync([FromQuery] UserDetail_GetByParam_Filter_DTO dto)
        {
            var result = await _service.GetAllUserDetailRelationInChartAsync(dto);
            return ResponseHandler(result);
        }
        
        
        //TODO Test **

        [HttpGet]
        [Route("SearchAllUserDetailAssistantsInChart")]
        public async Task<IActionResult> GetAllUserDetailAssistantsInChartAsync([FromQuery] UserDetail_GetByParam_Filter_DTO dto)
        {
            var result = await _service.GetAllUserDetailAssistantsInChartAsync(dto);
            return ResponseHandler(result);
        }
        
        //TODO Test **

        [HttpGet]
        [Route("SearchUserDetailBossInChart")]
        public async Task<IActionResult> GetUserDetailBossesInChartAsync([FromQuery] UserDetail_BossesInChart_Filter_DTO dto)
        {
            var result = await _service.GetUserDetailBossesInChartAsync(dto);
            return ResponseHandler(result);
        }

        //TODO Test **

        [HttpGet]
        [Route("SearchAllLowerUserPositions")]
        public async Task<IActionResult> GetAllLowerUserPositionsAsync([FromQuery] UserDetail_AllLowerUserPositions_Filter_DTO dto)
        {
            var result = await _service.GetAllLowerUserPositionsAsync(dto);
            return ResponseHandler(result);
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

