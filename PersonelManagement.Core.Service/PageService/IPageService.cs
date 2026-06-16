using GetWay.Share.Model.Personel.Core.Model;
using GetWay.Share.Model.Personel.Core.Model.PageVM;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelManagement.Core.Service
{
    public interface IPageService : IService<Page, PageInsertInputVM, BoolResult, PageUpdateInputVM, BoolResult, object, BoolResult, object, PageOutputDTO, PageListFilterVM, PageOutputDTO>
    {
        public Task<BoolResult> CreateAsync(PageInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, PageUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<PagedResult<PageOutputDTO>> ListAsync(PageListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<PageOutputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<Page_List_Output_DTO> GetByIds(PageGetByIds_Dto model, CancellationToken cancellationToken);

    }
}
