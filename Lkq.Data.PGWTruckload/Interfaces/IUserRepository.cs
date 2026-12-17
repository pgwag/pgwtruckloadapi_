using Lkq.Models.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<TlUsers>> GetUserList(string keyword);
        Task<bool> AddUser(TlUsers user, int roleId);
        Task<bool> UpdateUser(TlUsers user, int roleId);
        Task<IEnumerable<TlUserRoles>> GetUserByRoleId(long roleId);
        Task<IEnumerable<TlUserRoles>> GetUserRoleByUserId(long userId);
        Task<IEnumerable<TlRoles>> GetRolesList(string searchRoleName);
        Task<TlRoles> GetRoleById(long roleId);
        Task<bool> DeleteByRoleId(long roleId);
        Task<int> AddRole(TlRoles role);
        Task<int> UpdateRole(TlRoles role);
        Task<IEnumerable<TlAuditLogs>> GetAuditLogList(DateTime fromDate, DateTime toDate);
        Task<IEnumerable<TlPermission>> GetPermissionList(long roleId);
        Task<bool> UpdatePermission(IList<TlPermission> permission);
        Task<TlResources> GetResourceById(long resourceId);
        Task<List<TlPermission>> SetDefaultPermissionToRoles();

        Task<TLMappingTableObject> GetMappingObjectByTableName(string tableName);
        Task<TlUsers> GetUserbyUserId(int userId);
        Task<TlUsers> GetUserbyEmail(string email);
        Task<bool> CheckUserRoleExists(string roleName);
        Task<string> GetUserIdByEmail(string emailAddr);

        Task<string> GetEmailbyUniqueUserID(string uniqueUserID);
        public  Task<ValidUser> GetUserDetailsfromAgility(string uniqueUserID);
        Task<IEnumerable<TlResources>> GetAllResources();
        Task<(List<TlUsers>, List<TlRoles>, List<TlPermission>, List<TlResources>, string validUserId)> GetUsersRolePermissions(string email, string connectionString);
    }
}
