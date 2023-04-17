using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public abstract class AuditContext : DbContext
    {
        private readonly ICacheService _cacheService;
        private readonly IUserService _userService;
        public AuditContext()
        {
        }
        public AuditContext(DbContextOptions options, ICacheService cacheService, IUserService userService) : base(options)
        {
            this._cacheService = cacheService;
            this._userService = userService;
        }

        public virtual async Task<int> SaveChangesAsync(string userId = null)
        {
            //start
            var userID = GetUserIdFromToken();
            var auditEntries = OnBeforeSaveChanges(userID);
            var result = await base.SaveChangesAsync();
            OnAfterSaveChanges(auditEntries);
            //End
            return result;
        }

        private string GetUserIdFromToken()
        {
            var userDetails = new TlUsers();
            var emailId = _userService.GetLoggedOnUserEmailId().Result;
            _cacheService.TryGetValue<TlUsers>("UserId:" + emailId, out userDetails);
            return userDetails != null ? userDetails?.UserId.ToString() : "0";
        }

        private string GetMasterPrimaryKey(string tableName)
        {
            var mappingObjects = base.Set<TLMappingTableObject>().ToListAsync().Result;
            if (mappingObjects == null)
                return tableName;
            var mapping = mappingObjects.FirstOrDefault(x => x.TableName.Equals(tableName));
            return mapping.ObjectName;
        }

        private List<AuditEntry> OnBeforeSaveChanges(string userId)
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;
                var auditEntry = new AuditEntry();
                auditEntry.TableName = entry.Entity.GetType().Name;
                var mapping = this.GetMasterPrimaryKey(auditEntry.TableName);
                var masterPrimaryKey = string.Empty;
                auditEntry.UserId = userId;
                auditEntries.Add(auditEntry);
                foreach (var property in entry.Properties)
                {
                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue;
                    }

                    if (mapping == "Order Lines" && propertyName == "OrderNo")
                    {
                        auditEntry.MasterPrimaryKey[propertyName] = property.CurrentValue.ToString();
                    }
                    else if (mapping == "Customers" && (propertyName == "CustNo" || propertyName == "ShipToNo"))
                    {
                        auditEntry.MasterPrimaryKey[propertyName] = property.CurrentValue.ToString();
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.ChangedColumns[propertyName] = property.CurrentValue;
                            auditEntry.AuditType = AuditType.Create;
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            break;

                        case EntityState.Deleted:
                            var originalValue = entry.GetDatabaseValues()[property.Metadata.Name];
                            auditEntry.ChangedColumns[propertyName] = originalValue;
                            auditEntry.AuditType = AuditType.Delete;
                            auditEntry.OldValues[propertyName] = originalValue;
                            break;

                        case EntityState.Modified:
                            var originalValuefromDB = entry.GetDatabaseValues()[property.Metadata.Name];
                            if (originalValuefromDB?.ToString() == property.CurrentValue?.ToString()) property.IsModified = false;
                            if (propertyName == "InsertDate" || propertyName == "UserId")
                            {
                                property.IsModified = false;
                            }
                            if (property.IsModified)
                            {
                                var changeColumns = (originalValuefromDB != null ? originalValuefromDB : "Null") + " > " + (!string.IsNullOrEmpty(property.CurrentValue?.ToString()) ? property.CurrentValue : "Null");
                                auditEntry.ChangedColumns[propertyName] = changeColumns;
                                auditEntry.AuditType = AuditType.Update;
                                auditEntry.OldValues[propertyName] = originalValuefromDB;
                                auditEntry.NewValues[propertyName] = property.CurrentValue;
                            }
                            break;
                    }
                }
            }

            return auditEntries;

        }

        private void OnAfterSaveChanges(List<AuditEntry> auditEntries)
        {
            var transactionId = Guid.NewGuid().ToString();
            ChangeTracker.DetectChanges();
            foreach (var entry in ChangeTracker.Entries())
            {
                //var auditEntry = new AuditEntry();
                var tableName = entry.Entity.GetType().Name;
                //auditEntries.Add(auditEntry);
                foreach (var property in entry.Properties)
                {
                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        var auditEntry = auditEntries.FirstOrDefault(x => x.TableName == tableName);
                        if (auditEntry != null)
                        {
                            auditEntry.KeyValues[propertyName] = property.CurrentValue;
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            auditEntry.ChangedColumns[propertyName] = property.CurrentValue.ToString();
                            auditEntry.TransactionId = transactionId;
                            continue;
                        }
                    }
                }
            }


            foreach (var auditEntry in auditEntries)
            {
                var entity = auditEntry.ToAudit();
                if (entity.ActionType != "0")
                    base.Add<TlAuditLogs>(entity);
            }

            try
            {
                base.SaveChanges();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
