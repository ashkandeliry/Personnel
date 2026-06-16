using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using Service.Core.Service;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Personel.Core.Model;


namespace PersonelManagement.Core.Service
{
	public interface IUserRelationService : IService<UserRelation,UserRelationInsertInputVM,BoolResult,UserRelationUpdateInputVM,BoolResult,object,BoolResult,object,UserRelationOuputDTO,UserRelationListFilterVM,UserRelationOuputDTO>
	{
        public Task<BoolResult> CreateAsync(UserRelationInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserRelationUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserRelationOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<UserRelationOuputDTO>> ListAsync(UserRelationListFilterVM dto, CancellationToken cancellationToken);
        Task<List<UserRelationOuputDTO>> GetChildren(long UserId, CancellationToken cancellationToken);
    }
}

