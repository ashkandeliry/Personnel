using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using MapsterMapper;
using Microsoft.Extensions.Options;
using PersonelManagement.Core.Service;
using ProjectManagement.Core.Model;


namespace PersonelManagement.Domain
{
    public class TaskReportService : ITaskReportService 
    {
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;

        public TaskReportService(IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage) 
        {
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<PagedResult<TaskReportOnPersonnelListDTO>> ListAsync(PaginationVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            PagedResult<TaskReportOnPersonnelListDTO> PagedData = new PagedResult<TaskReportOnPersonnelListDTO>
            {
                CurrentPage = 1,//getData.CurrentPage,
                PageCount = 1,//getData.PageCount,
                PageSize = 1,//getData.PageSize,
                RowCount = 1,//getData.RowCount,
                TotalCount = 1//getData.TotalCount
            };
            //foreach (var item in getData.Results)
            //{
            //    //var fiterData = LanguageManager.FilterByLanguage(item.Title, dto.language);
            //    //if (fiterData != null && item.DeletedOnDate == null)
            //    //{
            //    //    var data = item.Adapt<PagedListSkillResponseDto>();
            //    //    data.Title = LanguageManager.FilterByLanguage(item.Title, dto.language).data;
            //    //}
            //}
            PagedData.Results.Add(new TaskReportOnPersonnelListDTO
            {
                FileId = null,
                FullName = "Test Name",
                OrganizationName = "Org 1",
                Price = 100000,
                ProgressPercent = 88,
                Status = ProjectManagmentStatus.Done,
                TaskTitle = "Service tunning",
                TaskType = "Task Type"
            });
            return PagedData;

        }

    }
}

