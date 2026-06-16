using GetWay.Share.Model.GeneralModels;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class HeathParametersController : BaseController
    {
        private readonly IHealthParametersService _service;
        public HeathParametersController(IHealthParametersService service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] HeathParameterInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] HeathParameterUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return HandleResult(result);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> GetByParam([FromQuery] HeathParametersFilterVM dto)
        {
            var result = await _service.GetByParams(dto);
            return HandleResult(result);
        }

    }
}

