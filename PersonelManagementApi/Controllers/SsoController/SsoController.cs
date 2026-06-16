using GetWay.Share.Model;
using GetWay.Share.Model.Personel.Core.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Service;
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class SsoController : BaseController
    {
        public SsoController(ISsoService service)
        {
            _service = service;
        }
        private readonly ISsoService _service;

        [HttpPost, Route("GetTokenByUserName"), AllowAnonymous]
        public async Task<IActionResult> GetTokenByUserName([FromBody] GetTokenByUserNameVM model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            return Ok(await _service.GetTokenByUserName(model, cancellationToken));
        }

        [HttpGet, Route("GetToken/{id}"), AllowAnonymous]
        public async Task<IActionResult> GetToken([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetToken(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }


        //[HttpGet, Route("GetTokenByOrganization/{id}")]
        //public async Task<IActionResult> GetTokenByOrganization([FromRoute] int id, CancellationToken cancellationToken)
        //{
        //    var result = await _service.GetTokenByOrganization(id, cancellationToken);
        //    if (result == null)
        //        return NotFound(SystemGeneralMessage.NotFound);
        //    return Ok(result);
        //}
        //[HttpGet, Route("GetTokenByUserPosition/{id}")]
        //public async Task<IActionResult> GetTokenByUserPosition([FromRoute] int id, CancellationToken cancellationToken)
        //{
        //    var result = await _service.GetTokenByUserPosition(id, cancellationToken);
        //    if (result == null)
        //    {
        //        return NotFound(SystemGeneralMessage.NotFound);
        //    }
        //    if (result.Result==false)
        //    {
        //        return BadRequest(result.Message);
        //    }
        //    return Ok(result);
        //}
        [HttpPost, Route("SendOTP"), AllowAnonymous]
        public async Task<IActionResult> SendOTP([FromBody] SendOTPVM sendOTPVM, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var result = await _service.SendOTP(sendOTPVM, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPost, Route("LoginByOTP"), AllowAnonymous]
        public async Task<IActionResult> LoginByOTP([FromBody] LoginByOTPVM loginByOTPVM, CancellationToken cancellationToken)
        {
            var result = await _service.LoginByOTP(loginByOTPVM, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpPost, Route("ResetPasswordByGuidCode"), AllowAnonymous]
        public async Task<IActionResult> ResetPasswordByGuidCode([FromBody] ResetPasswoedByOTPVM resetPasswoedByOTPVM, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var result = await _service.ResetPasswordByGuidCode(resetPasswoedByOTPVM, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPost, Route("ResetPasswordCheckOTP"), AllowAnonymous]
        public async Task<IActionResult> ResetPasswordCheckOTP([FromBody] ResetPasswoedCheckOTP resetPasswoedByOTPVM, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var result = await _service.CheckOTP(resetPasswoedByOTPVM, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet, Route("RefreshToken")]
        public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken)
        {
            var result = await _service.RefreshToken(cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Result)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet, Route("GetTokenDetaile")]
        public IActionResult GetTokenDetaile(CancellationToken cancellationToken)
        {
            var result = _service.GetTokenDetaile(cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet, Route("Authorize"), AllowAnonymous]
        public async Task<IActionResult> Authorize(CancellationToken cancellationToken)
        {
            var result = await _service.Authorize(cancellationToken);
            if (!result.Data)
                return Unauthorized();
            return Ok();
        }

        [HttpDelete, Route("RemoveToken")]
        public async Task<IActionResult> RemoveToken(CancellationToken cancellationToken)
        {
            var result = await _service.RemoveToken(cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet, Route("GetCaptch"), AllowAnonymous]
        public async Task<IActionResult> GetCaptch(CancellationToken cancellationToken)
        {
            var result = await _service.GetCaptch(cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }


        #region TokenController
        [HttpPost]
        [Route("Token")]
        public async Task<IActionResult> Create([FromBody] TokenInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpPut]
        [Route("Token/{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] TokenUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(id, dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpDelete]
        [Route("Token/{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpGet]
        [Route("Token/{id}")]
        public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("Token/List")]
        public async Task<IActionResult> PagedList([FromQuery] Token_List_Input_Model dto, [FromQuery] int? pageSize, [FromQuery] int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _service.ListAsync(dto, pageSize, pageIndex);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        #endregion
    }
}
