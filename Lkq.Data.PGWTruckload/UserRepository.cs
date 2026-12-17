using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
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

        public async Task<IEnumerable<TlResources>> GetAllResources()
        {
            var result = await _unitOfWork.Repository<TlResources>().FindAllAsync();
            return result;
        }

        public async Task<(List<TlUsers>, List<TlRoles>, List<TlPermission>, List<TlResources>, string)> GetUsersRolePermissions(string email, string connectionString)
        {
            List<TlUsers> tlUser = new List<TlUsers>();
            List<TlRoles> tlRole = new List<TlRoles>();
            List<TlPermission> tlPermission = new List<TlPermission>();
            List<TlResources> tlResources = new List<TlResources>();

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                using (OracleCommand cmd = new OracleCommand("TRUCKLOAD.P_USER_ROLE_PERMISSION_DTL", conn))
                {
                    var k = new
                    {
                        in_user_email_id = email,
                        out_send_user_data = "[]",
                        out_send_role_data = "[]",
                        out_send_permission_data = "[]",
                        out_send_resource_data = "[]",
                        out_valid_user_id = ">>"
                    };
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddObject(k);
                    var ds = cmd.ExecuteDataSet(k);

                    Func<string?, int> I = d => d?.Length > 0 ? int.Parse(d) : 0;
                    Func<string?, float> F = d => d?.Length > 0 ? float.Parse(d) : 0;
                    tlUser = ds.Tables.Count == 0 ? new List<TlUsers>() : ds.Tables[0].AsEnumerable().Select(x => new TlUsers()
                    {
                        UserId = I(x["USER_ID"]?.ToString()),
                        FirstName = x["FIRST_NAME"]?.ToString() + string.Empty,
                        LastName = x["LAST_NAME"]?.ToString() + string.Empty,
                        Email = x["EMAIL"]?.ToString() + string.Empty,
                        PhoneNumber = x["PHONE_NUMBER"]?.ToString() + string.Empty,
                        IsActive = x["ISACTIVE"]?.ToString() + string.Empty,
                        CSR_Inits = x["CSR_INITS"]?.ToString() + string.Empty,
                        DefaultLocNo = I(x["DEFAULT_LOC_NO"]?.ToString())
                    }).ToList();

                    tlRole = ds.Tables.Count == 0 ? new List<TlRoles>() : ds.Tables[1].AsEnumerable().Select(x => new TlRoles()
                    {
                        RoleId = I(x["ROLE_ID"]?.ToString()),
                        RoleName = x["ROLE_NAME"]?.ToString() + string.Empty,
                        Description = x["DESCRIPTION"]?.ToString() + string.Empty,
                        Active = x["ACTIVE"]?.ToString() + string.Empty,
                        UserId = x["USER_ID_NO"]?.ToString() + string.Empty
                    }).ToList();

                    tlPermission = ds.Tables.Count == 0 ? new List<TlPermission>() : ds.Tables[2].AsEnumerable().Select(x => new TlPermission()
                    {
                        PermissionId = I(x["PERMISSION_ID"]?.ToString()),
                        RoleId = I(x["ROLE_ID"]?.ToString()),
                        ResourceId = I(x["RESOURCE_ID"]?.ToString()),
                        ViewPermission = x["VIEW_PERMISSION"]?.ToString() + string.Empty,
                        EditPermission = x["EDIT_PERMISSION"]?.ToString() + string.Empty,
                        DeletePermission = x["DELETE_PERMISSION"]?.ToString() + string.Empty,
                        CreatePermission = x["CREATE_PERMISSION"]?.ToString() + string.Empty
                    }).ToList();

                    tlResources = ds.Tables.Count == 0 ? new List<TlResources>() : ds.Tables[3].AsEnumerable().Select(x => new TlResources()
                    {
                        ResourceID = I(x["RESOURCE_ID"]?.ToString()),
                        ResourceName = x["RESOURCE_NAME"]?.ToString() + string.Empty,
                        ResourceATTR = x["RESOURCE_ATTR"]?.ToString() + string.Empty,
                        ResourceATTRValue = x["RESOURCE_ATTR_VALUE"]?.ToString()
                    }).ToList();

                    string valideUserId = cmd.Parameters["out_valid_user_id"].Value.ToString() + string.Empty;

                    return (tlUser, tlRole, tlPermission, tlResources, valideUserId);
                }
            }
        }
    }
}
