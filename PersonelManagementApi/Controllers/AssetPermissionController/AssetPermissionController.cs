using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using Microsoft.AspNetCore.Mvc;
using PersonelManagement.Core.Service;
using PersonelManagement.Domain;

namespace PersonelManagementApi.Controllers
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class AssetPermissionController : BaseController
    {
        private readonly IAssetPermissionService _assetPermissionService;
        public AssetPermissionController(IAssetPermissionService assetPermissionService)
        {
            _assetPermissionService = assetPermissionService;
        }
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] AssetPermissionInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] AssetPermissionUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.UpdateAsync(id, dto, cancellationToken);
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
            var result = await _assetPermissionService.DeleteAsync(id, cancellationToken);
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
            var result = await _assetPermissionService.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList(
            [FromQuery] AssetPermissionListFilterVM? dto,
            [FromQuery] int? pageSize,
            [FromQuery] int? pageIndex,
            CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateAssetPermissionForUser")]
        public async Task<IActionResult> CreateAssetPermissionForUser([FromBody] UserAssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.CreateOrUpdateAssetPermissionForUser(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpPost]
        [Route("CreateAssetPermissionForPosition")]
        public async Task<IActionResult> CreateAssetPermissionForPosition([FromBody] PositionAssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.CreateOrUpdateAssetPermissionForPosition(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpPost]
        [Route("CreateAssetPermissionForOrganization")]
        public async Task<IActionResult> CreateAssetPermissionForOrganization([FromBody] OrganizationAssetPermissionCreateModel model, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.CreateOrUpdateAssetPermissionForOrganization(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetAllAssetPermissionForUser")]
        public async Task<IActionResult> GetAllAssetPermissionForUser([FromQuery] UserAssetPermissionGet model, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.GetAllAssetPermissionForUser(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetAllAssetPermissionForPosition")]
        public async Task<IActionResult> GetAllAssetPermissionForPosition([FromQuery] PositionAssetPermissionGet model, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.GetAllAssetPermissionForPosition(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetAllAssetPermissionForOrganization")]
        public async Task<IActionResult> GetAllAssetPermissionForOrganization([FromQuery] OrganizationAssetPermissionGet model, CancellationToken cancellationToken)
        {
            var result = await _assetPermissionService.GetAllAssetPermissionForOrganization(model, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }

}
