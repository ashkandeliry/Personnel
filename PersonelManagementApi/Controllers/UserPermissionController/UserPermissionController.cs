using GetWay.Share.Model;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using PersonelManagement.Domain;
using Service.Core.Service;

namespace PersonelManagementApi.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class UserPermissionController : BaseController 
    {
        private readonly IUserPermissionService _userPermissionService;
        public UserPermissionController(IUserPermissionService userPermissionService) 
        {
            _userPermissionService = userPermissionService;
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] UserPermissionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _userPermissionService.CreateAsync(dto, cancellationToken);
            if (result.Data <= 0)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UserPermissionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _userPermissionService.UpdateAsync(id, dto, cancellationToken);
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
            var result = await _userPermissionService.DeleteAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(long id, CancellationToken cancellationToken)
        {
            var result = await _userPermissionService.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        //[HttpGet]
        //[Route("List")]
        //public async Task<IActionResult> PagedList(
        //    [FromQuery] UserPermissionListFilterVM? dto,
        //    [FromQuery] int? pageSize,
        //    [FromQuery] int? pageIndex,
        //    CancellationToken cancellationToken)
        //{
        //    var result = await _userPermissionService.ListAsync(dto, pageSize, pageIndex, cancellationToken);
        //    if (result == null)
        //        return NotFound(SystemGeneralMessage.NotFound);
        //    return Ok(result);
        //}

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] UserPermissionListFilterVM dto,CancellationToken cancellationToken)
        {
            var result = await _userPermissionService.GetByParams(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }  
}
