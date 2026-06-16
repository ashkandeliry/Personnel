using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using X.PagedList;

namespace Service.Core.Service
{
    public interface IService<IEntity, CreateRequestDto, CreateResponseDto, UpdateRequestDto, UpdateResponseDto, DeleteRequestDto, DeleteResponseDto, GetRequestDto, GetResponseDto, PagedListRequestDto, PagedListResponseDto>
       where IEntity : class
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
        Task<CreateResponseDto> Create(CreateRequestDto createDto, CancellationToken cancellationToken);
        Task<UpdateResponseDto> Update(long id, UpdateRequestDto updateDto, CancellationToken cancellationToken);
        Task<DeleteResponseDto> Delete(long id, CancellationToken cancellationToken);
        Task<IPagedList<PagedListResponseDto>> List(PagedListRequestDto dto, int? size, int? page, CancellationToken cancellationToken);
        //Task<GetResponseDto> GetById(object id, CancellationToken cancellationToken);
        Task<GetResponseDto> Get(long id, CancellationToken cancellationToken);
        Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        //Task<DeleteResponseDto> DeleteById(object id, CancellationToken cancellation);
        //Task<UpdateResponseDto> UpdateById(object id, UpdateRequestDto updateDto, CancellationToken cancellationToken);

    }
}
