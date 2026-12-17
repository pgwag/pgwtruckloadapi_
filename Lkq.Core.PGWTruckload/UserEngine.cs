using AutoMapper;
using Lkq.Core.PGWTruckload.Common;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Paging;
using Lkq.ViewModel.PGWTruckload;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload.Interface;
using Microsoft.Extensions.Configuration;
using Lkq.Core.PGWTruckload.Utilities;

namespace Lkq.Core.PGWTruckload
{
    public class UserEngine : IUserEngine
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;
        private readonly ICacheService _cacheService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserEngine> _logger;
        private readonly IConvertDate _convertDate;
        private readonly AppSettings _appsettings;
        public IConfiguration _configuration { get; }
        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="customerRepository"></param>
        /// <param name="logger"></param>       
        public UserEngine(IMapper mapper, ICacheService cacheService, IUserService userService, IUserRepository userRepository, ILogger<UserEngine> logger, IConvertDate convertDate, IConfiguration config, AppSettings appSettings)
        {
            this._userRepository = userRepository;
            this._userService = userService;
            this._cacheService = cacheService;
            this._mapper = mapper;
            this._logger = logger;
            this._convertDate = convertDate;
            _configuration = config;
            _appsettings = appSettings;
        }

        public async Task<UserDetailSummary> GetUserList(string searchUser, UserFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var userList = new List<UserDetailsViewModel>();
            var userResult = await _userRepository.GetUserList(searchUser);
            userList = _mapper.Map<IEnumerable<UserDetailsViewModel>>(userResult).ToList();
            userList.ForEach(x => x.UserName = x.FirstName + " " + x.LastName);
            foreach (var user in userList)
            {
                user.RoleId = _userRepository.GetUserRoleByUserId(user.UserId).Result.FirstOrDefault().RoleId;
                var role = _userRepository.GetRolesList(string.Empty).Result;
                user.roleViewModel = _mapper.Map<RoleViewModel>(role.FirstOrDefault(x => x.RoleId.Equals(user.RoleId)));
                user.RoleName = user.roleViewModel.RoleName;
            }

            if (filters.UserName != null || filters.Email != null || filters.PhoneNumber != null || filters.RoleName != null || filters.DefaultLocNo != null)
            {
                userList = userList.Where(x => filters.UserName != null && (x.FirstName != null || x.LastName != null) && (x.FirstName.ToUpper().Contains(filters.UserName.ToUpper()) || x.LastName.ToUpper().Contains(filters.UserName.ToUpper())) || filters.UserName == null)
                   .Where(x => filters.Email != null && x.Email != null && x.Email.ToUpper().Contains(filters.Email.ToUpper()) || filters.Email == null)
                   .Where(x => filters.RoleName != null && x.RoleName != null && x.RoleName.ToUpper().Contains(filters.RoleName.ToUpper()) || filters.RoleName == null)
                   .Where(x => filters.PhoneNumber != null && x.PhoneNumber != null && x.PhoneNumber.ToUpper().Contains(filters.PhoneNumber.ToUpper()) || filters.PhoneNumber == null)
                   .Where(x => filters.DefaultLocNo != null && x.DefaultLocNo != null && x.DefaultLocNo == filters.DefaultLocNo || filters.DefaultLocNo == null)
                   .ToList();
            }

            var orderByProperty = typeof(UserDetailsViewModel).GetProperties().Where(x => x.Name.ToUpper() == sortColumn.ToUpper()).FirstOrDefault();
            var pagedData = PagedList<UserDetailsViewModel>.ToPagedList(userList, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedData.CurrentPage,
                HasNext = pagedData.HasNext,
                HasPrevious = pagedData.HasPrevious,
                PageSize = pagedData.PageSize,
                TotalCount = pagedData.TotalCount,
                TotalPages = pagedData.TotalPages
            };
            var objUserDetailSummary = new UserDetailSummary();
            objUserDetailSummary.userList = pagedData;
            objUserDetailSummary.pagingMetaData = pagingMetadata;
            return objUserDetailSummary;
        }

        public async Task<bool> AddUser(UserDetailsViewModel userView)
        {
            bool retValue = false;
            if (userView != null)
            {
                var existingUser = await _userRepository.GetUserbyEmail(userView.Email);
                if (existingUser == null)
                {
                    var result = _mapper.Map<TlUsers>(userView);
                    retValue = await _userRepository.AddUser(result, userView.RoleId);
                }
            }
            return retValue;

        }

        public async Task<bool> UpdateUser(UserDetailsViewModel userView)
        {
            bool retValue = false;
            if (userView != null)
            {
                var result = _mapper.Map<TlUsers>(userView);
                retValue = await _userRepository.UpdateUser(result, userView.RoleId);
            }
            return retValue;
        }

        public async Task<IEnumerable<RoleViewModel>> GetRoleList(string searchRoleName, SortingOrderEnum orderby, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var roles = new List<RoleViewModel>();
            var roleList = await _userRepository.GetRolesList(searchRoleName);
            if (roleList.Count() > 0) roles = _mapper.Map<IEnumerable<RoleViewModel>>(roleList).ToList();

            foreach (var role in roles)
            {
                var userList = _userRepository.GetUserByRoleId(role.RoleId).Result;
                var permissions = _userRepository.GetPermissionList(role.RoleId).Result;
                var permissionCount = 0;
                foreach (var permission in permissions)
                {
                    if (permission.CreatePermission == "1")
                        permissionCount++;
                    if (permission.ViewPermission == "1")
                        permissionCount++;
                    if (permission.EditPermission == "1")
                        permissionCount++;
                    if (permission.DeletePermission == "1")
                        permissionCount++;
                }
                role.PermissionCount = permissionCount;
                role.UserCount = userList.Count();
            }

            var orderByProperty = typeof(RoleViewModel).GetProperties().Where(x => x.Name.ToUpper() == sortColumn.ToUpper()).FirstOrDefault();
            var pagedData = PagedList<RoleViewModel>.ToPagedList(roles, 1,
                roles.Count(), orderby, x => orderByProperty.GetValue(x));

            return pagedData;
        }

        public async Task<RoleViewModel> GetRoleById(long roleId)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var role = new RoleViewModel();
            if (roleId > 0)
            {
                var roleList = await _userRepository.GetRoleById(roleId);
                if (roleList != null) role = _mapper.Map<RoleViewModel>(roleList);
                var permissionList = await _userRepository.GetPermissionList(roleId);
                if (permissionList.Count() > 0) role.Permissions = _mapper.Map<IEnumerable<PermissionViewModel>>(permissionList).ToList();
                var resourceList = await _userRepository.GetAllResources();
                foreach (var permission in role.Permissions)
                {
                    //var resource = _userRepository.GetResourceById(permission.ResourceId).Result;
                    permission.ResourceName = resourceList.Where(x => x.ResourceID == permission.ResourceId).Select(x => x.ResourceName).FirstOrDefault(); //resource.ResourceName;
                    permission.ResourceAttr = resourceList.Where(x => x.ResourceID == permission.ResourceId).Select(x => x.ResourceATTR).FirstOrDefault(); //resource.ResourceATTR;
                    permission.ResourceAttrValue = resourceList.Where(x => x.ResourceID == permission.ResourceId).Select(x => x.ResourceATTRValue).FirstOrDefault(); //resource.ResourceATTRValue;
                }
                var userList = _userRepository.GetUserByRoleId(role.RoleId).Result;
                role.UserCount = userList.Count();
            }
            else
            {
                var defaultPermission = await _userRepository.SetDefaultPermissionToRoles();
                var permissions = _mapper.Map<List<PermissionViewModel>>(defaultPermission);
                var resourceList = await _userRepository.GetAllResources();
                foreach (var permision in permissions)
                {
                    //var resource = await _userRepository.GetResourceById(permision.ResourceId);
                    permision.ResourceName = resourceList.Where(x => x.ResourceID == permision.ResourceId).Select(x => x.ResourceName).FirstOrDefault(); //resource.ResourceName;
                    permision.ResourceAttrValue = resourceList.Where(x => x.ResourceID == permision.ResourceId).Select(x => x.ResourceATTRValue).FirstOrDefault();  //resource.ResourceATTRValue;
                }

                role.Permissions = permissions;
            }

            role.Permissions = role.Permissions.OrderBy(x => x.ResourceName).ThenBy(x => x.ResourceAttrValue).ToList();

            return role;
        }

        public async Task<bool> DeleteByRoleId(long roleID)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            if (roleID > 0)
            {
                var userRole = await _userRepository.GetUserByRoleId(roleID);
                if (userRole.Count() > 0) return false;
                return await _userRepository.DeleteByRoleId(roleID);
            }
            return false;
        }

        public async Task<string> AddRole(RoleViewModel roleView)
        {
            string retValue = " ";
            if (roleView != null)
            {
                var existingRoles = await _userRepository.CheckUserRoleExists(roleView.RoleName);
                if (!existingRoles)
                {
                    string userId = await _userService.GetLoggedOnUserId();
                    var result = _mapper.Map<TlRoles>(roleView);
                    result.UserId = userId;
                    result.Active = Constants.ACTIVE_IND_Y;
                    //result.ModifiedBy = "Admin";
                    result.InsertDate =_convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
                    var roleId = await _userRepository.AddRole(result);
                    var permission = _mapper.Map<List<TlPermission>>(roleView.Permissions);
                    permission.Select(c => { c.RoleId = roleId; c.UserId = userId; c.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result; return c; }).ToList();
                    if (await _userRepository.UpdatePermission(permission))
                    { retValue = ""; }

                }
                else
                {
                    retValue = Constants.ROLE_EXISTS;
                }
            }
            return retValue;
        }

        public async Task<RoleViewModel> EditRole(RoleViewModel roleView)
        {            
            string userId = await _userService.GetLoggedOnUserId();
            var result =await _userRepository.GetRoleById(roleView.RoleId);
            result.Active = Constants.ACTIVE_IND_Y;
            result.UpdateUserId = userId;            
            result.UpdateDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result;
            var roleId = await _userRepository.UpdateRole(result);            
            var permission = _mapper.Map<List<TlPermission>>(roleView.Permissions);
            permission.Select(c => { c.RoleId = roleId; c.UserId = userId; c.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result; return c; }).ToList();
            await _userRepository.UpdatePermission(permission);

            return roleView;
        }

        public async Task<UserAuditSummary> GetAuditLogList(string userName, DateTime fromDate, DateTime toDate, AuditFilterViewModel filters, int pageSize, int pageNumber, SortingOrderEnum sortOrder, string sortColumn)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var userAdudit = new List<UserAuditViewModel>();
            string strtDt = fromDate.ToUniversalTime().ToString("MM-dd-yy 00:00:01");
            string endDt = toDate.ToUniversalTime().ToString("MM-dd-yy 11:59:59");
            var userAuditList = await _userRepository.GetAuditLogList(Convert.ToDateTime(strtDt), Convert.ToDateTime(endDt)); // Dates coming in 12:00AM format. Data for To Date should also show even if time past 12:00AM.
            if (userAuditList.Count() > 0) 
                userAdudit = _mapper.Map<IEnumerable<UserAuditViewModel>>(userAuditList).ToList();
            var userList = await _userRepository.GetUserList(string.Empty);

            foreach (var audit in userAdudit)            {

                if (audit.UserId == "0")
                    audit.UserName = _userService.GetLoggedOnUserName().Result;
                else
                {
                    audit.UserName = userList.FirstOrDefault(x => x.UserId == Convert.ToInt32(audit.UserId))?.FirstName;
                }
                audit.ObjectType = MappingObjectType(audit.ObjectType);
            }

           // if (userName != string.Empty) userAdudit = userAdudit.Where(x => x.UserName.ToUpper().Contains(userName.ToUpper())).ToList();

            userAdudit = userAdudit.GroupBy(c => new
            {
                c.TimeStamp,
                c.MasterPrimaryKey,
            }).Select((n) =>
                            new UserAuditViewModel
                            {
                                AuditId = n.First().AuditId,
                                UserId = n.First().UserId,
                                UserName = n.First().UserName,
                                TimeStamp = n.First().TimeStamp,
                                ActionType = n.First().ActionType,
                                ObjectType = n.First().ObjectType,
                                PrimaryKey = n.First().PrimaryKey,
                                MasterPrimaryKey = n.First().MasterPrimaryKey,
                                Newvalue = n.First().Newvalue,
                                OldValue = n.First().OldValue,
                                TransactionId = n.First().TransactionId,
                                AffectedColumns = String.Join(",", n.Select(y => y.AffectedColumns))
                            }).ToList();
            foreach (var user in userAdudit)
            {
                user.PrimaryKey = user.PrimaryKey.TrimStart('{').TrimEnd('}').Replace("\"", "");
                user.Values = user.AffectedColumns?.TrimStart('{').TrimEnd('}').Replace("\"", "");
                //user.ObjectType = MappingObjectType(user.ObjectType);
            }
            if (filters.UserName != null || filters.TimeStamp != null || filters.ActionType != null || filters.ObjectType != null || filters.PrimaryKey != null || filters.Values != null)
            {
                userAdudit = userAdudit.Where(x => filters.UserName != null && x.UserName != null && x.UserName.ToUpper().Contains(filters.UserName.ToUpper()) || filters.UserName == null)                    
                   .Where(x => filters.ActionType != null && x.ActionType != null && x.ActionType.ToUpper().Contains(filters.ActionType.ToUpper()) || filters.ActionType == null)
                   .Where(x => filters.TimeStamp != null && x.TimeStamp != null && x.TimeStamp.Date == filters.TimeStamp.GetValueOrDefault().Date  || filters.TimeStamp == null)
                   .Where(x => filters.ObjectType != null && x.ObjectType != null && x.ObjectType.ToUpper().Contains(filters.ObjectType.ToUpper()) || filters.ObjectType == null)
                   .Where(x => filters.PrimaryKey != null && x.PrimaryKey != null && x.PrimaryKey.ToUpper().Contains(filters.PrimaryKey.ToUpper()) || filters.PrimaryKey == null)
                   .Where(x => filters.Values != null && x.Values != null && x.Values.ToUpper().Contains(filters.Values.ToUpper()) || filters.Values == null)
                   .ToList();
            }
            
            var orderByProperty = typeof(UserAuditViewModel).GetProperties().Where(x => x.Name.ToUpper() == sortColumn.ToUpper()).FirstOrDefault();
            var pagedData = PagedList<UserAuditViewModel>.ToPagedList(userAdudit, pageNumber,
                pageSize, sortOrder, x => orderByProperty.GetValue(x));

            PagingMetadata pagingMetadata = new PagingMetadata()
            {
                CurrentPage = pagedData.CurrentPage,
                HasNext = pagedData.HasNext,
                HasPrevious = pagedData.HasPrevious,
                PageSize = pagedData.PageSize,
                TotalCount = pagedData.TotalCount,
                TotalPages = pagedData.TotalPages
            };
            var objAuditSummary = new UserAuditSummary();
            objAuditSummary.auditList = pagedData;
            objAuditSummary.pagingMetaData = pagingMetadata;
            return objAuditSummary;
        }

        public async Task<UserDetailsViewModel> GetUserDetails()
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var permissions = new List<PermissionViewModel>();
            //var validUserId = await _userService.GetLoggedOnUserUniqueId();
            var userEmailId = _userService.GetLoggedOnUserEmailId().Result;//no need
            string ConnString = _appsettings.APPTLConnStr;
            _logger.LogInformation("TRUCKLOAD.P_USER_ROLE_PERMISSION_DTL Procedure Call started!..");
            var userRolePermissionDetails = await _userRepository.GetUsersRolePermissions(userEmailId, ConnString);
            
            if (!userRolePermissionDetails.Item1.Any()) return null;
            var userDetails = _mapper.Map<UserDetailsViewModel>(userRolePermissionDetails.Item1.FirstOrDefault());
            
            if (!userRolePermissionDetails.Item2.Any()) return null;
            userDetails.roleViewModel = _mapper.Map<RoleViewModel>(userRolePermissionDetails.Item2.FirstOrDefault());
            userDetails.RoleName = userDetails.roleViewModel.RoleName;
            //Get user Id from validUser table
            //userDetails.ValidUserId = await _userRepository.GetUserIdByEmail(userDetails.Email); //token userid --1 ARG2000. ValidUSer --Select * from arg2000.validuser;
            userDetails.ValidUserId = userRolePermissionDetails.validUserId;

            if (userRolePermissionDetails.Item3.Count() > 0) permissions = _mapper.Map<IEnumerable<PermissionViewModel>>(userRolePermissionDetails.Item3).ToList();
            var resourceList = userRolePermissionDetails.Item4.ToList();
            foreach (var permission in permissions)
            {
                //var resource = _userRepository.GetResourceById(permission.ResourceId).Result;
                permission.ResourceName = resourceList.Where(x => x.ResourceID == permission.ResourceId).Select(x => x.ResourceName).FirstOrDefault(); //resource.ResourceName;
                permission.ResourceAttr = resourceList.Where(x => x.ResourceID == permission.ResourceId).Select(x => x.ResourceATTR).FirstOrDefault(); //resource.ResourceATTR;
                permission.ResourceAttrValue = resourceList.Where(x => x.ResourceID == permission.ResourceId).Select(x => x.ResourceATTRValue).FirstOrDefault(); //resource.ResourceATTRValue;
            }
            userDetails.PermissionViewModel = permissions;

            _cacheService.Set("UserId:" + userEmailId, userDetails);
            return userDetails;
        }

        public async Task<bool> UpdatePermission(IList<PermissionViewModel> permissionView)
        {
            bool retValue = false;
            if (permissionView != null)
            {
                var result = _mapper.Map<IList<TlPermission>>(permissionView);
                string userId = await _userService.GetLoggedOnUserId();
                result.Select(c => { c.UserId = userId; c.InsertDate = _convertDate.ConvertToEasternTime(DateTime.UtcNow).Result; return c; }).ToList();
                retValue = await _userRepository.UpdatePermission(result);
            }
            return retValue;
        }

        private string MappingObjectType(string tableName)
        {
            var mappingObjects = _userRepository.GetMappingObjectByTableName(tableName).Result;

            if (mappingObjects == null)
                return tableName;

            return mappingObjects.ObjectName;
        }

        public void SetCache(string Name)
        {
            _cacheService.Set(Name, "The value is set in servver 1 cache Name:" + Name);
        }

        public string GetCache(string Name)
        {
            string value = string.Empty;
            _cacheService.TryGetValue<string>(Name, out value);
            return value;
        }

        //    public async Task<bool> DeleteUser(UserDetailsViewModel userView)
        //    {
        //        _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
        //        bool retValue = false;
        //        if (userView?.UserId != 0)
        //        {
        //             retValue = await _userRepository.DeleteUser(userView.UserId);                                
        //        }
        //        return retValue;
        //    }
        public async Task<string> GetCSRInitsbyEmail(string emailID)
        {
            _logger.LogInformation(MethodBase.GetCurrentMethod().DeclaringType.FullName + " Start");
            var csrInits =  _userRepository.GetUserbyEmail(emailID).Result?.CSR_Inits;
            return csrInits;
        }
    }
}
