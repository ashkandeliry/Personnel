using GetWay.Share.Model;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Mvc;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;

namespace PersonelManagementApi.Controllers.PageController
{
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    [ApiController]
    public class PageController : BaseController
    {
        private readonly IPageService _pageService;
        public PageController(IPageService pageService)
        {
            _pageService = pageService;
        }
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Create([FromBody] PageInsertInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _pageService.CreateAsync(dto, cancellationToken);
            if (!result.Data)
                return BadRequest(result.Message);
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] PageUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var result = await _pageService.UpdateAsync(id, dto, cancellationToken);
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
            var result = await _pageService.DeleteAsync(id, cancellationToken);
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
            var result = await _pageService.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }

        [HttpGet]
        [Route("List")]
        public async Task<IActionResult> PagedList(
            [FromQuery] PageListFilterVM? dto,
            [FromQuery] int? pageSize,
            [FromQuery] int? pageIndex,
            CancellationToken cancellationToken)
        {
            var result = await _pageService.ListAsync(dto, pageSize, pageIndex, cancellationToken);
            if (result == null)
                return NotFound(SystemGeneralMessage.NotFound);
            return Ok(result);
        }
    }
}
