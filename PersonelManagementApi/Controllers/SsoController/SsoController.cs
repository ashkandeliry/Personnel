using CoreApiResponse;
using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Api.Controllers;
using PersonelManagement.Core.Service;
using BaseController = Service.Api.Controllers.BaseController;
using GetWay.Share.Model;
using static HRBoxLibrary.Helper.Utilities.ResultModel;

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

        [HttpGet, Route("GetTokenByOrganization/{id}")]
        public async Task<IActionResult> GetTokenByOrganization([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetTokenByOrganization(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet, Route("GetTokenByUserPosition/{id}")]
        public async Task<IActionResult> GetTokenByUserPosition([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetTokenByUserPosition(id, cancellationToken);
            if (result == null)
            {
                return NotFound(SystemGeneralMessage.NotFound);
            }
            if (result.Result==false)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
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
            if (result == null)
                return Unauthorized(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return Unauthorized(result.Message);
            return Ok(result);
        }

        [HttpGet, Route("RemoveToken")]
        public async Task<IActionResult> RemoveToken(CancellationToken cancellationToken)
        {
            var result = await _service.RemoveToken(cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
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
    }
}
