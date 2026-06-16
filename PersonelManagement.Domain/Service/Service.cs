using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Mapster;
using MapsterMapper;
using Service.Core.DataSource;
using Service.Core.Service;
using X.PagedList;
using X.PagedList.Extensions;

namespace Service.Domain
{
    public class Service<Entity, CreateRequestDto, CreateResponseDto, UpdateRequestDto, UpdateResponseDto, DeleteRequestDto, DeleteResponseDto, GetRequestDto, GetResponseDto, PagedListRequestDto, PagedListResponseDto>
        :
        IService<Entity, CreateRequestDto, CreateResponseDto, UpdateRequestDto, UpdateResponseDto, DeleteRequestDto, DeleteResponseDto, GetRequestDto, GetResponseDto, PagedListRequestDto, PagedListResponseDto>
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
        private readonly IRepository<Entity> _repository;
        private readonly IMapper _mapper;
        public Service(IRepository<Entity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public virtual async Task<CreateResponseDto> Create(CreateRequestDto createDto, CancellationToken cancellation)
        {
            var entity = _mapper.Map<Entity>(createDto);
            await _repository.AddAsync(entity, cancellation);
            return _mapper.Map<CreateResponseDto>(entity);
        }

        //public virtual async Task<DeleteResponseDto> Delete(DeleteRequestDto deleteDto, CancellationToken cancellation)
        //{
        //    var entity = _mapper.Map<Entity>(deleteDto);
        //    await _repository.DeleteAsync(entity, cancellation);
        //    return _mapper.Map<DeleteResponseDto>(entity);
        //}
        public virtual async Task<DeleteResponseDto> Delete(long id, CancellationToken cancellation)
        {
            var entity = _repository.GetById(id);
            await _repository.DeleteAsync(entity, cancellation);
            return _mapper.Map<DeleteResponseDto>(entity);
        }

        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //public virtual async Task<GetResponseDto> Get(GetRequestDto getDto, CancellationToken cancellationToken)
        //{
        //    var entity = await _repository.Entities.FirstOrDefaultAsync();
        //    return _mapper.Map<GetResponseDto>(entity);
        //}

        public virtual async Task<GetResponseDto> Get(long id, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(cancellationToken, id);
            return _mapper.Map<GetResponseDto>(entity);
        }

        public virtual async Task<IPagedList<PagedListResponseDto>> List(PagedListRequestDto dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int page_size = pageSize ?? 10;
            int page_index = pageIndex ?? 1;
            var list = _repository.Entities.AsQueryable().ProjectToType<PagedListResponseDto>();
            return list.ToPagedList(page_size, page_index);
        }

        public virtual async Task<UpdateResponseDto> Update(long id, UpdateRequestDto updateDto, CancellationToken cancellationToken)
        {
            var getDate = await Get(id, cancellationToken);
            var entity = _mapper.Map<Entity>(getDate);
            await _repository.UpdateAsync(entity, cancellationToken);
            return _mapper.Map<UpdateResponseDto>(entity);
        }

        //public virtual async Task<UpdateResponseDto> UpdateById(object id,UpdateRequestDto updateDto, CancellationToken cancellationToken)
        //{
        //    var entity = _repository.GetById(id);
        //    entity = _mapper.Map<Entity>(updateDto);
        //    await _repository.UpdateAsync(entity, cancellationToken);
        //    return _mapper.Map<UpdateResponseDto>(entity);
        //}
    }
}
