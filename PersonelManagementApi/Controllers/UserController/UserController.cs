using GetWay.Core.Model;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Models;
using Messaging.Core.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Api.Controllers;


namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserController : GenericController<User, UserInsertInputVM, BoolResult, UserUpdateInputVM, BoolResult, object, BoolResult, object, UserOuputDTO, UserListFilterVM, UserOuputDTO>
    {
        private readonly IUserService _service;
        public UserController(IUserService service) : base(service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost, Route("Registration")]
        public async Task<IActionResult> Registration([FromBody] CreateRegistration model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _service.UserRegistration(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPost]
        [Route("")]
        public override async Task<IActionResult> Create([FromBody] UserInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public override async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserUpdateInputVM dto, CancellationToken cancellationToken)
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
        [Route("List")]
        public override async Task<IActionResult> PagedList([FromQuery] UserListFilterVM dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost, Route("UserRegistrationOtp")]
        public async Task<IActionResult> UserRegistrationOtp([FromBody] RegisterByOTPVM model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _service.UserRegistrationOtp(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet, Route("GetUserChildRelation/{id}")]
        public async Task<IActionResult> GetUserChildRelation([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetUserChildRelation(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet, Route("GetByToken")]
        public async Task<IActionResult> GetByToken(CancellationToken cancellationToken)
        {
            var result = await _service.GetByToken(cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpPost, Route("UploadImage")]
        public async Task<IActionResult> UploadImage([FromForm] UploadUserProfile model, CancellationToken cancellationToken)
        {
            var result = await _service.UploadUserProfile(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPost, Route("UploadSignature")]
        public async Task<IActionResult> UploadSignature([FromForm] UploadUserSignature model, CancellationToken cancellationToken)
        {
            var result = await _service.UploadUserSignature(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpGet, Route("GetUserImages")]
        public async Task<IActionResult> GetUserImages([FromRoute] int UserId, CancellationToken cancellationToken)
        {
            var result = await _service.GetUserImages(UserId, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet, Route("ListForMessagingApi")]
        public async Task<IActionResult> ListForMessagingApi([FromQuery] UserContactSearchVM model, CancellationToken cancellationToken)
        {
            var result = await _service.ListForMessagingApi(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        
        
        [HttpGet, Route("GetPersonnelInfo")]
        public async Task<IActionResult> GetPersonnelInfo([FromQuery] GetPersonnelInfoForSalaryInputDTO model, CancellationToken cancellationToken)
        {
            var result = await _service.GetPersonnelInfo(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet, Route("GetForMessagingApi/{id}")]
        public async Task<IActionResult> GetForMessagingApi([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetForMessagingApi(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

    }
}

