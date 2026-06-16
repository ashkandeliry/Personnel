using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;
using GetWay.Share.Model.GeneralModels;


namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserEducationController : BaseController
    {
        private readonly IUserEducationService _service;
        public UserEducationController(IUserEducationService service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] EducationVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            return HandleResult(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] EducationVM dto, CancellationToken cancellationToken)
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
        public async Task<IActionResult> GetByParam([FromQuery] EducationListVM dto)
        {
            var result = await _service.GetByParams(dto);
            return HandleResult(result);
        }

    }
}

