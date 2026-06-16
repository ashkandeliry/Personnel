using GetWay.Share.Model.GeneralModels;
using Messaging.Core.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Service;



namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    [Route("api/v1/User")]

    public class UserController : BaseController
    {
        private readonly IUserService _service;
        public UserController(IUserService service)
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
        public async Task<IActionResult> Create([FromBody] UserInputVM dto, CancellationToken cancellationToken)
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
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserInputVM dto, CancellationToken cancellationToken)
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
        public async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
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
        public async Task<IActionResult> Get([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("UserMinimizedInfo/{id}")]
        public async Task<IActionResult> GetMinimizedInfoAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetMinimizedInfoAsync(id, cancellationToken);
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


        //TODO Test **

        [HttpGet, Route("GetByPersonnelCode")]
        public async Task<IActionResult> GetByPersonelCodeAsync([FromQuery] int code, [FromQuery] int organizationId, CancellationToken cancellationToken)
        {
            var result = await _service.GetByPersonelCodeAsync(code, organizationId, cancellationToken);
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
            if (string.IsNullOrWhiteSpace(result.FileUrl))
                return BadRequest(result);
            return Ok(result);
        }
        [HttpPost, Route("UploadSignature")]
        public async Task<IActionResult> UploadSignature([FromForm] UploadUserSignature model, CancellationToken cancellationToken)
        {
            var result = await _service.UploadUserSignature(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (string.IsNullOrWhiteSpace(result.FileUrl))
                return BadRequest(result);
            return Ok(result);
        }
        [HttpGet, Route("GetUserImages/{UserId}")]
        public async Task<IActionResult> GetUserImages([FromRoute] int UserId, CancellationToken cancellationToken)
        {
            var result = await _service.GetUserImages(UserId, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet, Route("ListForMessagingApi")]
        public async Task<IActionResult> GetContacts([FromQuery] UserContactSearchVM model, CancellationToken cancellationToken)
        {
            var result = await _service.GetContacts(model, cancellationToken);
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

        //[HttpGet]
        //[Route("GetAllEmployee")]
        //public async Task<IActionResult> GetAllEmployee([FromQuery] string? name, [FromQuery] string? states, CancellationToken cancellationToken)
        //{
        //    var result = await _service.GetAllEmployee(states, name, cancellationToken);
        //    return Ok(result);
        //}

        [HttpPost]
        [Route("GetPersonnelInfo")]
        public async Task<IActionResult> GetPersonnelInfo([FromBody] GetPersonnelInfoForSalaryInputDTO model)
        {
            var result = await _service.GetPersonnelInfo(model);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        //TODO Test **

        [HttpGet]
        [Route("GetUsersByPositionParam")]
        public async Task<IActionResult> GetUsersByPositionInfoAsync([FromQuery] Filter_UserByPosition_Model model)
        {
            var result = await _service.GetUsersByPositionInfoAsync(model);
            return HandleResult(result);
        }

        //TODO Test **
        [HttpGet]
        [Route("GetUsersByPosition/{id}")]
        public async Task<IActionResult> GetUsersByPositionIdAsync([FromRoute] int id, [FromQuery] PagingDto pagination)
        {
            var result = await _service.GetUsersByPositionIdAsync(id, pagination);
            return HandleResult(result);
        }


        //TODO Test **

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> GetByParam([FromQuery] UserListFilterVM dto)
        {
            var result = await _service.GetByParams(dto);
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

