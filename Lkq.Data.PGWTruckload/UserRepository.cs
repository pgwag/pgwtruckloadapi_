using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Lkq.Data.PGWTruckload
{
    public class UserRepository : IUserRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        
        public UserRepository(IUnitOfWork unitOfWork, IUserService userService)
        {
            this._unitOfWork = unitOfWork;
            this._userService = userService;           
        }

        public async Task<int> AddRole(TlRoles role)
        {
            await _unitOfWork.Repository<TlRoles>().AddAsync(role);
            //await SetDefaultPermissionToRoles(role.RoleId);
            return role.RoleId;
        }

        public async Task<int> UpdateRole(TlRoles role)
        {
            await _unitOfWork.Repository<TlRoles>().UpdateAsync(role);
            //await SetDefaultPermissionToRoles(role.RoleId);
            return role.RoleId;
        }

        public async Task<List<TlPermission>> SetDefaultPermissionToRoles()
        {
            var permissionList = new List<TlPermission>();
            var resourceList = _unitOfWork.Repository<TlResources>().FindAllAsync().Result;

            foreach (var resource in resourceList)
            {
                var permission = new TlPermission() { RoleId = 0, ResourceId = resource.ResourceID, CreatePermission = "0", ViewPermission = "1", EditPermission = "0", DeletePermission = "0" };
                permissionList.Add(permission);
            }

            return permissionList;
        }

        public async Task<bool> AddUser(TlUsers user, int roleId)
        {
            string userId = await _userService.GetLoggedOnUserId();
            user.InsertUserId = userId;            
            user.InsertDate = ConvertToEasternTime(DateTime.UtcNow);
            await _unitOfWork.Repository<TlUsers>().AddAsync(user);
            var userRole = new TlUserRoles { UserId = user.UserId, RoleId = roleId, InsertUserId = userId, InsertDate = ConvertToEasternTime(DateTime.UtcNow) };
            await _unitOfWork.Repository<TlUserRoles>().AddAsync(userRole);
            return true;
        }

        public async Task<bool> UpdateUser(TlUsers user, int roleId)
        {
            string userId = await _userService.GetLoggedOnUserId();
            var tlUser = await _unitOfWork.Repository<TlUsers>().GetByIdAsync(user.UserId);
            tlUser.UpdateUserId = userId;
            tlUser.UpdateDate = ConvertToEasternTime(DateTime.UtcNow);
            tlUser.IsActive = user.IsActive;
            tlUser.FirstName=user.FirstName;
            tlUser.LastName=user.LastName;
            tlUser.PhoneNumber=user.PhoneNumber;
            tlUser.DefaultLocNo = user.DefaultLocNo;
            var userRole = _unitOfWork.Repository<TlUserRoles>().FindAllAsync(x => x.UserId == Convert.ToInt32(user.UserId)).Result.FirstOrDefault();
            userRole.RoleId = roleId;
            userRole.UpdateUserId = userId;
            userRole.UpdateDate = ConvertToEasternTime(DateTime.UtcNow);
            _unitOfWork.StartTransaction();
            try
            {
                await _unitOfWork.Repository<TlUserRoles>().UpdateAsync(userRole);
                await _unitOfWork.Repository<TlUsers>().UpdateAsync(tlUser);
                _unitOfWork.EndTransaction();
            }
            catch (Exception)
            {
                _unitOfWork.RollBackTransaction();
            }
            return true;
        }

        public async Task<bool> DeleteByRoleId(long roleId)
        {
            var permissionList = await _unitOfWork.Repository<TlPermission>().FindAllAsync(x => x.RoleId == Convert.ToInt32(roleId));
            var role = await _unitOfWork.Repository<TlRoles>().FindAllAsync(x => x.RoleId == Convert.ToInt32(roleId));
            permissionList.ToList().ForEach(x => { _unitOfWork.Repository<TlPermission>().RemoveAsync(x); });

            await _unitOfWork.Repository<TlRoles>().RemoveAsync(role.FirstOrDefault());
            return true;
        }

        public async Task<IEnumerable<TlAuditLogs>> GetAuditLogList(DateTime fromDate, DateTime toDate )
        {
            return await _unitOfWork.Repository<TlAuditLogs>().FindAllAsync(x => x.TimeStamp >= fromDate && x.TimeStamp <= toDate);
        }

        public async Task<TlRoles> GetRoleById(long roleId)
        {
            var role = await _unitOfWork.Repository<TlRoles>().FindAllAsync(x => x.RoleId == Convert.ToInt32(roleId));
            return role.FirstOrDefault();
        }

        public async Task<IEnumerable<TlRoles>> GetRolesList(string searchRoleName)
        {
            if (searchRoleName != string.Empty)
            {
                return await _unitOfWork.Repository<TlRoles>().FindAllAsync(x => x.RoleName.ToUpper().Contains(searchRoleName.ToUpper()));
            }
            return await _unitOfWork.Repository<TlRoles>().FindAllAsync();
        }

        public async Task<IEnumerable<TlUserRoles>> GetUserByRoleId(long roleId)
        {
            return await _unitOfWork.Repository<TlUserRoles>().FindAllAsync(x => x.RoleId == Convert.ToInt32(roleId));
        }

        public async Task<IEnumerable<TlUserRoles>> GetUserRoleByUserId(long userId)
        {
            return await _unitOfWork.Repository<TlUserRoles>().FindAllAsync(x => x.UserId == Convert.ToInt32(userId));
        }

        public async Task<IEnumerable<TlUsers>> GetUserList(string keyword)
        {
            if (keyword != string.Empty)
            {
                return await _unitOfWork.Repository<TlUsers>().FindAllAsync(x => x.FirstName.ToUpper().Contains(keyword.ToUpper()) || x.LastName.ToUpper().Contains(keyword.ToUpper()));
            }
            return await _unitOfWork.Repository<TlUsers>().FindAllAsync();
        }

        public async Task<IEnumerable<TlPermission>> GetPermissionList(long roleId)
        {
            return await _unitOfWork.Repository<TlPermission>().FindAllAsync(x => x.RoleId == roleId);
        }

        public async Task<TlResources> GetResourceById(long resourceId)
        {
            var result = await _unitOfWork.Repository<TlResources>().FindAllAsync(x => x.ResourceID == resourceId);
            return result.FirstOrDefault();
        }

        public async Task<TLMappingTableObject> GetMappingObjectByTableName(string tableName)
        {
            var result = await _unitOfWork.Repository<TLMappingTableObject>().FindAllAsync(x => x.TableName == tableName);
            return result.FirstOrDefault();
        }

        public async Task<bool> UpdatePermission(IList<TlPermission> permissions)
        {
            var permissionLists = await _unitOfWork.Repository<TlPermission>().FindAllAsync(x => x.RoleId == Convert.ToInt32(permissions.FirstOrDefault().RoleId));
            foreach (var obj in permissionLists)
            {
                await _unitOfWork.Repository<TlPermission>().RemoveAsync(obj);
            }

            foreach (var permission in permissions)
            {
                try
                {
                    await _unitOfWork.Repository<TlPermission>().AddAsync(permission);
                }
                catch (Exception)
                {

                    throw;
                }
            }
            return true;
        }
        public async Task<TlUsers> GetUserbyUserId(int userId)
        {
            var result = await _unitOfWork.Repository<TlUsers>().FindAllAsync(x => x.UserId == userId);
            return result.FirstOrDefault();
        }

        public async Task<TlUsers> GetUserbyEmail(string email)
        {
            var result = await _unitOfWork.Repository<TlUsers>().FindAllAsync(x => x.Email.ToUpper() == email.ToUpper());
            return result.FirstOrDefault();
        }

        public async Task<bool> CheckUserRoleExists(string roleName)
        {
            var result = await _unitOfWork.Repository<TlRoles>().FindAllAsync(x => x.RoleName.ToUpper() == roleName.ToUpper());
            return result.Count() > 0 ? true : false;
        }

        public async Task<string> GetUserIdByEmail(string emailAddr)
        {
            var result = await _unitOfWork.Repository<ValidUser>().FindAllAsync(x => x.EmailADDR.ToUpper() == emailAddr.ToUpper());
            return result.FirstOrDefault() == null ? string.Empty : result.FirstOrDefault().UserIdNo;
        }
        public DateTime ConvertToEasternTime(DateTime inputDt)
        {
            try
            {
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                DateTime easternTime = TimeZoneInfo.ConvertTime(inputDt, easternZone);
                return easternTime;
            }
            catch (TimeZoneNotFoundException ex)
            {
                TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
                DateTime easternTime = TimeZoneInfo.ConvertTime(inputDt, easternZone);
                return easternTime;
            }
        }

        public async Task<string> GetEmailbyUniqueUserID(string uniqueUserID)
        {
            var result = await _unitOfWork.Repository<ValidUser>().FindAllAsync(x => x.UserIdNo.ToUpper() == uniqueUserID.ToUpper());
            return result.FirstOrDefault() == null ? string.Empty : result.FirstOrDefault().EmailADDR;
        }

        public async Task<ValidUser> GetUserDetailsfromAgility(string uniqueUserID)
        {
            var result = await _unitOfWork.Repository<ValidUser>().FindAllAsync(x => x.UserIdNo.ToUpper() == uniqueUserID.ToUpper());
            return result.FirstOrDefault();
        }

    }
}
