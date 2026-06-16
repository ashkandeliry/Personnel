using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;

namespace PersonelManagement.Core.DataSource;

public interface IUserEducationRepository : IRepository<UserEducation>
{
    //Task<PagedResult<UserEducation>> ListAsync(int? page, int? pageSize,long userId,CancellationToken cancellationToken);
    Task<SPResult<EducationDtoList>> GetByParam(EducationListVM model);
    Task<List<UserEducation>> GetAllForElasticsAsync(CancellationToken cancellationToken);
}