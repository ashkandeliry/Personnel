using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface ISocialMediaService : IService<SocialMedium, SocialMediaInsertInputVM, BoolResult, SocialMediaUpdateInputVM, BoolResult, object, BoolResult, object, SocialMediaOuputDTO, SocialMediaListFilterVM, SocialMediaOuputDTO>
    {
        public Task<BoolResult> CreateAsync(SocialMediaInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, SocialMediaUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<SocialMediaOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<SocialMediaOuputDTO>> ListAsync(PaginationVM dto, CancellationToken cancellationToken);

    }
}

