using GetWay.Share.Model;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;

namespace PersonelManagementApi.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class AssetPermissionTypeController : BaseController
    {
        private readonly IAssetPermissionTypeService _assetPermissionTypeService;
        public AssetPermissionTypeController(IAssetPermissionTypeService assetPermissionTypeService) 
        {
            _assetPermissionTypeService = assetPermissionTypeService;
        }
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] AssetPermissionTypeInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionTypeService.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] AssetPermissionTypeUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionTypeService.UpdateAsync(id, dto, cancellationToken);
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
            var result = await _assetPermissionTypeService.DeleteAsync(id, cancellationToken);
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
            var result = await _assetPermissionTypeService.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        //[HttpGet]
        //[Route("List")]
        //public async Task<IActionResult> PagedList(
        //    [FromQuery] AssetPermissionTypeListFilterVM? dto,
        //    [FromQuery] int? pageSize,
        //    [FromQuery] int? pageIndex,
        //    CancellationToken cancellationToken)
        //{
        //    var result = await _assetPermissionTypeService.ListAsync(dto, pageSize, pageIndex, cancellationToken);
        //    if (result == null)
        //        return NotFound(SystemGeneralMessage.NotFound);
        //    return Ok(result);
        //}
        
        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList([FromQuery] AssetPermissionTypeListFilterVM dto, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionTypeService.GetByParams(dto, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }
}
