using HRBoxLibrary.Helper.Models;
using Personel.Core.Model;
using PersonelManagement.Core.Model;


namespace PersonelManagement.Core.Service
{
    public interface IUserCourseService 
    {
        public Task<BoolResult> CreateAsync(UsersCourseInsertInputVM model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(int id, UsersCourseUpdateInputVM model, CancellationToken cancellationToken);
        public Task<UsersCourseOuputDTO> GetAsync(int id, CancellationToken cancellationToken);
        public Task<ServiceResult<UsersCourseOuputDTOList>> GetByParams(UsersCourseListFilterVM model);


    }
}
