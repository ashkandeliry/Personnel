using HRBoxLibrary.Helper.Attributes;
using HRBoxLibrary.Helper.Enum;
using Microsoft.AspNetCore.Mvc;
using Service.Core.Service;
namespace Service.Api.Controllers
{
    public class GenericController<Entity, CreateRequestDto, CreateResponseDto, UpdateRequestDto, UpdateResponseDto, DeleteRequestDto, DeleteResponseDto, GetRequestDto, GetResponseDto, PagedListRequestDto, PagedListResponseDto>
        : BaseController
       where Entity : class
       where CreateRequestDto : class
       where CreateResponseDto : class
       where UpdateRequestDto : class
       where UpdateResponseDto : class
       where DeleteRequestDto : class
       where DeleteResponseDto : class
       where GetRequestDto : class
       where GetResponseDto : class
       where PagedListRequestDto : class
       where PagedListResponseDto : class
    {
        private readonly IService<Entity, CreateRequestDto, CreateResponseDto, UpdateRequestDto, UpdateResponseDto, DeleteRequestDto, DeleteResponseDto, GetRequestDto, GetResponseDto, PagedListRequestDto, PagedListResponseDto> _service;

        public GenericController(IService<Entity, CreateRequestDto, CreateResponseDto, UpdateRequestDto, UpdateResponseDto, DeleteRequestDto, DeleteResponseDto, GetRequestDto, GetResponseDto, PagedListRequestDto, PagedListResponseDto> service)
        {
            _service = service;
        }
        [HttpPost]
        [Route("")]
        public virtual async Task<IActionResult> Create([FromBody] CreateRequestDto dto, CancellationToken cancellationToken)
        {
            return CustomResult(await _service.Create(dto, cancellationToken));
        }
        [HttpPut]
        [Route("{id}")]
        public virtual async Task<IActionResult> Update(long id, [FromBody] UpdateRequestDto dto, CancellationToken cancellationToken)
        {
            return CustomResult(await _service.Update(id, dto, cancellationToken));
        }
        //[HttpPut("[action]")]
        //public virtual async Task<IActionResult> UpdateById(int id, UpdateRequestDto dto, CancellationToken cancellationToken)
        //{
        //    return CustomResult(await _service.UpdateById(id, dto, cancellationToken));
        //}
        [HttpDelete]
        [Route("{id}")]
        public virtual async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
        {
            return CustomResult(await _service.Delete(id, cancellationToken));
        }
        //[HttpDelete("[action]")]
        //public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        //{
        //    return CustomResult(await _service.DeleteById(id, cancellationToken));
        //}
        [HttpGet]
        [Route("{id}")]
        public virtual async Task<IActionResult> Get(long id, CancellationToken cancellationToken)
        {
            return CustomResult(await _service.Get(id, cancellationToken));
        }
        //[HttpGet]
        //[Route("{id}")]
        //public virtual async Task<IActionResult> Get([FromRoute] long id, Language language, CancellationToken cancellationToken)
        //{
        //    return CustomResult(await _service.Get(id, language, cancellationToken));
        //}
        [HttpGet]
        [Route("List")]
        public virtual async Task<IActionResult> PagedList([FromQuery] PagedListRequestDto dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            return CustomResult(await _service.List(dto, pageSize, pageIndex, cancellationToken));
        }
    }
}
