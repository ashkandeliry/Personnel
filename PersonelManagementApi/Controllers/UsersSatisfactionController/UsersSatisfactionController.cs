using Microsoft.AspNetCore.Mvc;
using CoreApiResponse;
using HRBoxLibrary.Helper.Models;
using Service.Api.Controllers;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using GetWay.Share.Model;
namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UsersSatisfactionController : GenericController<UsersSatisfaction, UsersSatisfactionInsertInputVM, BoolResult, UsersSatisfactionUpdateInputVM, BoolResult, object, BoolResult, object, UsersSatisfactionOuputDTO, UsersSatisfactionListFilterVM, UsersSatisfactionOuputDTO>
    {
        private readonly IUsersSatisfactionService _service;
        public UsersSatisfactionController(IUsersSatisfactionService service) : base(service)
        {
            _service = service;
        }

        //TODO AddGateway
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] CreateSatisfactionVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.Create(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        //TODO AddGateway
        [HttpGet]
        [Route("ListByMonthAndYear")]
        public async Task<IActionResult> ListByMonthAndYear([FromQuery] GetSatisfactionsVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListByMonthAndYear(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }


        //TODO AddGateway
        [HttpGet]
        [Route("ListByMonthAndYearAndUserId")]
        public async Task<IActionResult> ListByMonthAndYearAndUserId([FromQuery] GetSatisfactionsVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListByMonthAndYearAndUserId(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        
        //TODO AddGateway
        [HttpGet]
        [Route("ListByMonthAndYearAndDay")]
        public async Task<IActionResult> ListByMonthAndYearAndDay([FromQuery] GetSatisfactionsVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.ListByMonthAndYearAndDay(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }


        [NonAction]
        public override Task<IActionResult> Create([FromBody] UsersSatisfactionInsertInputVM dto, CancellationToken cancellationToken)
        {
            return base.Create(dto, cancellationToken);
        }
        [NonAction]
        public override Task<IActionResult> Get(long id, CancellationToken cancellationToken)
        {
            return base.Get(id, cancellationToken);
        }
        [NonAction]
        public override Task<IActionResult> PagedList([FromQuery] UsersSatisfactionListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            return base.PagedList(dto, pageSize, pageIndex, cancellationToken);
        }
        [NonAction]
        public override Task<IActionResult> Update(long id, [FromBody] UsersSatisfactionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            return base.Update(id, dto, cancellationToken);
        }
        [NonAction]
        public override Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            return base.Delete(id, cancellationToken);
        }

    }
}

