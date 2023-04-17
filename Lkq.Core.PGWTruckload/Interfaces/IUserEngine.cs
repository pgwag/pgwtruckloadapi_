using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Interfaces
{
    public interface IUserEngine
    {
        Task<UserDetailSummary> GetUserList(string searchUser, UserFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<bool> AddUser(UserDetailsViewModel UserDetailsViewModel);
        Task<bool> UpdateUser(UserDetailsViewModel UserDetailsViewModel);
        Task<IEnumerable<RoleViewModel>> GetRoleList(string searchRoleName, SortingOrderEnum orderby, string sortColumn);
        Task<RoleViewModel> GetRoleById(long roleId);
        Task<bool> DeleteByRoleId(long roleId);
        Task<string> AddRole(RoleViewModel roleViewModel);
        Task<RoleViewModel> EditRole(RoleViewModel roleViewModel);
        Task<UserAuditSummary> GetAuditLogList(string userName, DateTime fromDate, DateTime toDate, AuditFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn);
        Task<UserDetailsViewModel> GetUserDetails();
        Task<bool> UpdatePermission(IList<PermissionViewModel> permissionViewModel);

        void SetCache(string Name);
        string GetCache(string Name);
        Task<string> GetCSRInitsbyEmail(string emailID);
    }
}
