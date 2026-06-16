using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;
using GetWay.Share.Model.GeneralModels;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserHeathParametersController : BaseController
    {
        private readonly IUserHealthParametersService _service;
        public UserHeathParametersController(IUserHealthParametersService service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] UserHealthParametersInsertInputvm dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UserHealthParametersUpdateInputvm dto, CancellationToken cancellationToken)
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
        [Route("Lists")]
        public async Task<IActionResult> PagedList([FromQuery] UserHealthParametersFilter dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpGet, Route("{id}")]

        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> GetByParam([FromQuery] UserHealthParametersFilter dto)
        {
            var result = await _service.GetByParams(dto);
            return HandleResult(result);
        }
    }
}

