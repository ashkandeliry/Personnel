using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model.PersonnelV2._0.UserDetail;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Utilities;
using Messaging.Core.Model.TBL_Message;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Infrastructure.DAL.Repositories;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;


namespace PersonelManagement.Infrastructure.DAL
{
    public class UserDetailRepository : Repository<UserDetail>, IUserDetailRepository
    {
        public UserDetailRepository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo) : base(dbContext, requestInfo)
        {
        }

        public async Task<UserDetail> GetByUserId(long UserId, CancellationToken cancellationToken)
        {
            return await Table.Where(w => w.UserId == UserId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<HRBoxLibrary.Helper.Utilities.PagedResult<UserDetail>> List(int PageIndex, int Pagesize, CancellationToken cancellationToken)
        {
            int TotalCount = 0;
            TotalCount = await Table.CountAsync(cancellationToken);
            return await Table.GetPagedAsync(PageIndex, Pagesize, TotalCount, cancellationToken);
        }

        public Task<HRBoxLibrary.Helper.Utilities.PagedResult<SmallUserOutputDto>> SearchByOrganizationIdAndDisplayName(long OrgId, CancellationToken cancellationToken, string DisplayOrRoleName, string OrderBy, int PageIndex, int PageSize, int[] States = null, bool IsDesc = true)
        {
            throw new NotImplementedException();
        }
        // TODO move to sp
        //public Task<HRBoxLibrary.Helper.Utilities.PagedResult<SmallUserOutputDto>> SearchByOrganizationIdAndDisplayName(long OrgId, CancellationToken cancellationToken, string DisplayOrRoleName, string OrderBy, int PageIndex, int PageSize, int[] States = null, bool IsDesc = true)
        //{
        //    return SearchSmallUsersByOrganizationIdAndDisplayNameAndPersonelCode(OrgId,DisplayOrRoleName,OrderBy,PageIndex,PageSize, cancellationToken,States,IsDesc);
        //}

        //public async Task<HRBoxLibrary.Helper.Utilities.PagedResult<SmallUserOutputDto>> SearchSmallUsersByOrganizationIdAndDisplayNameAndPersonelCode(long OrganizationId, string DisplayOrRoleName, string OrderBy, int PageIndex, int PageSize, CancellationToken cancellationToken, int[] States = null,  bool IsDesc = true, string PersonelCode = "", string NationalCode = "", int JobId = -1, string PhoneNumber = "")
        //{
        //    var query = DbContext.Users
        //        .Join(DbContext.UserDetails,
        //        u => u.UserId,
        //        ud => ud.UserId,
        //        (u, ud) => new { User = u, UserDetail = ud }
        //        )
        //        .Join(DbContext.UserOrganizations,
        //        u => u.User.UserId,
        //        uo => uo.UserId,
        //        (u, uo) => new { User = u, UserOrganization = uo })
        //        .Join(DbContext.UserPositions,
        //        u => u.User.User.UserId,
        //        up => up.UserId,
        //        (u, up) => new { User = u, UserPosition = up })
        //        .Join(DbContext.Positions,
        //        a => a.UserPosition.PositionId,
        //        u => u.Id,
        //        (a, u) => new { UserPosition = a, Position = u })
        //        .Select(ud => ud.UserPosition)
        //        .Where(w =>
        //        !string.IsNullOrWhiteSpace(PhoneNumber) ? w.User.User.User.Mobile.Contains(PhoneNumber) : 1 == 1
        //        &&
        //        !string.IsNullOrWhiteSpace(PersonelCode) ? w.User.UserOrganization.PersonnelCode.Equals(PersonelCode) : 1 == 1

        //        &&
        //        !string.IsNullOrWhiteSpace(NationalCode) ? w.User.User.User.NationalCode.Contains(NationalCode) : 1 == 1

        //        &&
        //        !string.IsNullOrWhiteSpace(DisplayOrRoleName) ?
        //        (w.User.User.User.DisplayName.Contains(DisplayOrRoleName) ||
        //        w.UserPosition.Position.JobName.Contains(DisplayOrRoleName)) : 1 == 1
        //        &&
        //        JobId > 0 ?
        //        (w.UserPosition.Position.JobId.Equals(JobId)) : 1 == 1
        //        &&
        //        (States != null && States.Length > 0) ?
        //        States.Contains(w.User.User.User.PanelStatus.Value) : 1 == 1
        //        );
        //    if(string.IsNullOrWhiteSpace(OrderBy))
        //        query = query.OrderBy($"User.User.User.UserId {(IsDesc ? "descending" : "ascending")}");
        //    else
        //        query = query.OrderBy($"User.User.User.{OrderBy} {(IsDesc ? "descending" : "ascending")}");


        //    int TotalCount = await query.CountAsync(cancellationToken);
        //    var result = await query.Select(x => new SmallUserOutputDto()
        //    {
        //        UserID = x.User.User.User.UserId,
        //        FirstName = x.User.User.User.FirstName,
        //        LastName = x.User.User.User.LastName,
        //        DefaultOrganizationId = x.User.User.User.DefaultOrganizationId,
        //        NationalCode = x.User.User.User.NationalCode,
        //        CreatedOnDate = x.User.User.User.CreatedOnDate,
        //        LastModifiedOnDate = x.User.User.User.LastModifiedOnDate,
        //        PersonnelCode = x.User.UserOrganization.PersonnelCode,
        //        Mobile = x.User.User.User.Mobile,
        //        CurentOrgRoleNames = x.UserPosition.Position.JobName
        //    }).GetPagedAsync(PageIndex,PageSize,TotalCount,cancellationToken);
        //    return result;
        //}
    }
}

