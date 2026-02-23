using MealsOnWheels.Data.Entities.AuditProcess;
using MealsOnWheels.Data.Entities.Master;
using MealsOnWheels.Data.Entities.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MealsOnWheels.Data.Extensions
{
    public static class DbContextOptionsBuilderExtensions
    {
        public static DbContextOptionsBuilder AddCustomValue(this DbContextOptionsBuilder optionsBuilder, string key, object value)
        {
            var extension = optionsBuilder.Options.FindExtension<CustomOptionsExtension>() ?? new CustomOptionsExtension();
            extension.AddCustomValue(key, value);
            ((IDbContextOptionsBuilderInfrastructure)optionsBuilder).AddOrUpdateExtension(extension);
            return optionsBuilder;
        }

        public static object GetCustomValue(this DbContextOptions options, string key)
        {
            var extension = options.FindExtension<CustomOptionsExtension>();
            return extension?.GetCustomValue(key) ?? "";
        }

        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    Name = "MealsOnWheels Owner",
                    Description = "MealsOnWheels Owner (Super Admin)",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Role
                {
                    Id = 2,
                    Name = "MealsOnWheels Team Member",
                    Description = "MealsOnWheels Team Member (Admin)",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Role
                {
                    Id = 3,
                    Name = "Audit Manager",
                    Description = "Audit Manager (Auditor)",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Role
                {
                    Id = 4,
                    Name = "Audit Team Member",
                    Description = "Audit Team Member (Auditor)",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Role
                {
                    Id = 5,
                    Name = "Auditee Manager",
                    Description = "Auditee Manager (Auditee)",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Role
                {
                    Id = 6,
                    Name = "Auditee Team Member",
                    Description = "Auditee Team Member (Auditee)",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<Industry>().HasData(
                new Industry
                {
                    Id = 1,
                    Name = "Technology",
                    Description = "Technology Description",
                    CreatedBy = 0,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<Vendor>().HasData(
                new Vendor
                {
                    Id = 1,
                    Name = "Vendor Name",
                    Description = "Vendor Description",
                    IndustryId = 1,
                    CreatedBy = 0,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    BusinessSPOCS = "BusinessSPOCS Data",
                    CriticalityServices = "CriticalityServices Data"
                }
            );

            modelBuilder.Entity<AuditType>().HasData(
                new AuditType
                {
                    Id = 1,
                    Name = "Internal",
                    Description = "Internal",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new AuditType
                {
                    Id = 2,
                    Name = "External",
                    Description = "External",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new AuditType
                {
                    Id = 3,
                    Name = "Client",
                    Description = "Client",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new AuditType
                {
                    Id = 4,
                    Name = "Third Party",
                    Description = "Third Party",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    EmployeeCode = "EC-001",
                    Email = "admin@admin.com",
                    FirstName = "Admin",
                    LastName = "User",
                    PhoneNumber = "9876543210",
                    ProfilePhotoPath = "Photo.png",
                    IsMfa = false,
                    VendorId = 1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                 new User
                 {
                     Id = 2,
                     EmployeeCode = "EC-002",
                     Email = "sjpkumar@q3tech.com",
                     FirstName = "SPJ",
                     LastName = "Sharma",
                     PhoneNumber = "9876543210",
                     ProfilePhotoPath = "Photo.png",
                     IsMfa = false,
                     VendorId = 1,
                     CreatedBy = 1,
                     CreatedOn = DateTime.Now,
                     IsActive = true
                 }
            );

            modelBuilder.Entity<UserLogin>().HasData(
                new UserLogin
                {
                    Id = 1,
                    UserId = 1,
                    Username = "admin@admin.com",
                    Password = "Admin@12345789",
                    SecurityStamp = "",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new UserLogin
                {
                    Id = 2,
                    UserId = 2,
                    Username = "sjpkumar@q3tech.com",
                    Password = "Testing@1234567890",
                    SecurityStamp = "",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<UserPasswordHistory>().HasData(
                new UserPasswordHistory
                {
                    Id = 1,
                    UserId = 1,
                    Password = "Admin@123456789",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new UserPasswordHistory
                {
                    Id = 2,
                    UserId = 2,
                    Password = "Testing@1234567890",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<RoleUser>().HasData(
                new RoleUser
                {
                    RoleId = 1,
                    UserId = 1,
                },
                new RoleUser
                {
                    RoleId = 2,
                    UserId = 1,
                },
                new RoleUser
                {
                    RoleId = 1,
                    UserId = 2,
                },
                new RoleUser
                {
                    RoleId = 2,
                    UserId = 2,
                },
                new RoleUser
                {
                    RoleId = 3,
                    UserId = 2,
                },
                new RoleUser
                {
                    RoleId = 4,
                    UserId = 2,
                }
            );

            modelBuilder.Entity<Status>().HasData(
                new Status
                {
                    Id = 1,
                    Name = "Created",
                    Description = "Audit Created",
                    Type = "Audit",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                 new Status
                 {
                     Id = 2,
                     Name = "Initiated",
                     Description = "Audit Initiated",
                     Type = "Audit",
                     CreatedBy = 1,
                     CreatedOn = DateTime.Now,
                     IsActive = true
                 },
                new Status
                {
                    Id = 3,
                    Name = "In Progress",
                    Description = "Audit Inprogress",
                    Type = "Audit",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 4,
                    Name = "Completed",
                    Description = "Audit Status",
                    Type = "Audit",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 5,
                    Name = "Effective",
                    Description = "Effective",
                    Type = "Effectiveness",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 6,
                    Name = "Partially Effective",
                    Description = "Partially Effective",
                    Type = "Effectiveness",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 7,
                    Name = "Non-Effective",
                    Description = "Non-Effective",
                    Type = "Effectiveness",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 8,
                    Name = "Opportunity for improvement",
                    Description = "Opportunity for improvement",
                    Type = "Effectiveness",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 9,
                    Name = "Walkthrough Pending",
                    Description = "Walkthrough Pending",
                    Type = "ProcessWalkthrough",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 10,
                    Name = "Walkthrough InProgress",
                    Description = "Walkthrough InProgress",
                    Type = "ProcessWalkthrough",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 11,
                    Name = "Walkthrough Skipped",
                    Description = "Walkthrough Skipped",
                    Type = "ProcessWalkthrough",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 12,
                    Name = "Walkthrough Completed",
                    Description = "Walkthrough Completed",
                    Type = "ProcessWalkthrough",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 13,
                    Name = "Open",
                    Description = "ControlObservation",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 14,
                    Name = "Closed",
                    Description = "ControlObservation",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 15,
                    Name = "Evidence Requested",
                    Description = "Evidence Requested",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 16,
                    Name = "Evidence Review Pending",
                    Description = "Evidence Review Pending",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 17,
                    Name = "Evidence Submitted",
                    Description = "Evidence Submitted",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 18,
                    Name = "Evidences Accepted",
                    Description = "Evidences Accepted",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 19,
                    Name = "Evidences Rejected",
                    Description = "Evidences Rejected",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 20,
                    Name = "Evidences Clarification Required",
                    Description = "Evidences Clarification Required",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 21,
                    Name = "Evidences Partially Approved",
                    Description = "Evidences Partially Approved",
                    Type = "ControlEvidence",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 22,
                    Name = "Accept",
                    Description = "Evidence Accepted",
                    Type = "ControlEvidenceFileUpload",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 23,
                    Name = "Reject",
                    Description = "Evidence Rejected",
                    Type = "ControlEvidenceFileUpload",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Status
                {
                    Id = 24,
                    Name = "Clarification Required",
                    Description = "Evidence Clarification Required",
                    Type = "ControlEvidenceFileUpload",
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<Permission>().HasData(
                new Permission
                {
                    Id = 1,
                    Name = "View",
                    Description = "View",
                    DisplaySequence = 1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Permission
                {
                    Id = 2,
                    Name = "Add",
                    Description = "Add",
                    DisplaySequence = 2,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Permission
                {
                    Id = 3,
                    Name = "Edit",
                    Description = "Edit",
                    DisplaySequence = 3,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Permission
                {
                    Id = 4,
                    Name = "Delete",
                    Description = "Delete",
                    DisplaySequence = 4,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<Module>().HasData(
                new Module
                {
                    Id = 1,
                    Name = "Dashboard",
                    Description = "Dashboard",
                    DisplaySequence = 1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 2,
                    Name = "Audits",
                    Description = "Audits",
                    DisplaySequence = 2,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 3,
                    Name = "Role Management",
                    Description = "Role",
                    DisplaySequence = 3,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 4,
                    Name = "Template Management",
                    Description = "Template",
                    DisplaySequence = 4,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 5,
                    Name = "Application Management",
                    Description = "Application",
                    DisplaySequence = 5,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 6,
                    Name = "Vendor Management",
                    Description = "Vendor",
                    DisplaySequence = 6,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 7,
                    Name = "Industry Management",
                    Description = "Industry",
                    DisplaySequence = 7,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 8,
                    Name = "Control Management",
                    Description = "Control",
                    DisplaySequence = 8,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 9,
                    Name = "Reports",
                    Description = "Report",
                    DisplaySequence = 9,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 10,
                    Name = "User Management",
                    Description = "User",
                    DisplaySequence = 10,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 11,
                    Name = "Audit Trail",
                    Description = "Trail",
                    DisplaySequence = 11,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                },
                new Module
                {
                    Id = 12,
                    Name = "Domain Management",
                    Description = "Domain",
                    DisplaySequence = 12,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<ModulePermission>().HasData(
                new { Id = 1, ModuleId = 1, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 2, ModuleId = 2, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 3, ModuleId = 2, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 4, ModuleId = 2, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 5, ModuleId = 2, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 6, ModuleId = 3, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 7, ModuleId = 3, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 8, ModuleId = 3, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 9, ModuleId = 3, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 10, ModuleId = 4, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 11, ModuleId = 4, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 12, ModuleId = 4, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 13, ModuleId = 4, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 14, ModuleId = 5, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 15, ModuleId = 5, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 16, ModuleId = 5, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 17, ModuleId = 5, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 18, ModuleId = 6, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 19, ModuleId = 6, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 20, ModuleId = 6, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 21, ModuleId = 6, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 22, ModuleId = 7, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 23, ModuleId = 7, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 24, ModuleId = 7, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 25, ModuleId = 7, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 26, ModuleId = 8, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 27, ModuleId = 8, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 28, ModuleId = 8, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 29, ModuleId = 8, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 30, ModuleId = 9, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 31, ModuleId = 10, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 32, ModuleId = 10, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 33, ModuleId = 10, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 34, ModuleId = 10, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 35, ModuleId = 11, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 36, ModuleId = 12, PermissionId = 1, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 37, ModuleId = 12, PermissionId = 2, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 38, ModuleId = 12, PermissionId = 3, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true },
                new { Id = 39, ModuleId = 12, PermissionId = 4, CreatedBy = 1, CreatedOn = DateTime.Now, IsActive = true }
                );

            modelBuilder.Entity<ModulePermissionRoles>().HasData(
                new { RoleId = 1, ModulePermissionsId = 1 },
                new { RoleId = 2, ModulePermissionsId = 1 },
                new { RoleId = 3, ModulePermissionsId = 1 },
                new { RoleId = 4, ModulePermissionsId = 1 },
                new { RoleId = 5, ModulePermissionsId = 1 },
                new { RoleId = 6, ModulePermissionsId = 1 },
                new { RoleId = 1, ModulePermissionsId = 2 },
                new { RoleId = 2, ModulePermissionsId = 2 },
                new { RoleId = 3, ModulePermissionsId = 2 },
                new { RoleId = 4, ModulePermissionsId = 2 },
                new { RoleId = 5, ModulePermissionsId = 2 },
                new { RoleId = 6, ModulePermissionsId = 2 },
                new { RoleId = 1, ModulePermissionsId = 3 },
                new { RoleId = 2, ModulePermissionsId = 3 },
                new { RoleId = 3, ModulePermissionsId = 3 },
                new { RoleId = 4, ModulePermissionsId = 3 },
                new { RoleId = 5, ModulePermissionsId = 3 },
                new { RoleId = 1, ModulePermissionsId = 4 },
                new { RoleId = 2, ModulePermissionsId = 4 },
                new { RoleId = 3, ModulePermissionsId = 4 },
                new { RoleId = 4, ModulePermissionsId = 4 },
                new { RoleId = 5, ModulePermissionsId = 4 },
                new { RoleId = 6, ModulePermissionsId = 4 },
                new { RoleId = 1, ModulePermissionsId = 5 },
                new { RoleId = 2, ModulePermissionsId = 5 },
                new { RoleId = 3, ModulePermissionsId = 5 },
                new { RoleId = 4, ModulePermissionsId = 5 },
                new { RoleId = 5, ModulePermissionsId = 5 },
                new { RoleId = 6, ModulePermissionsId = 5 },
                new { RoleId = 1, ModulePermissionsId = 6 },
                new { RoleId = 2, ModulePermissionsId = 6 },
                new { RoleId = 3, ModulePermissionsId = 6 },
                new { RoleId = 4, ModulePermissionsId = 6 },
                new { RoleId = 5, ModulePermissionsId = 6 },
                new { RoleId = 6, ModulePermissionsId = 6 },
                new { RoleId = 1, ModulePermissionsId = 7 },
                new { RoleId = 2, ModulePermissionsId = 7 },
                new { RoleId = 1, ModulePermissionsId = 8 },
                new { RoleId = 2, ModulePermissionsId = 8 },
                new { RoleId = 1, ModulePermissionsId = 9 },
                new { RoleId = 1, ModulePermissionsId = 10 },
                new { RoleId = 2, ModulePermissionsId = 10 },
                new { RoleId = 3, ModulePermissionsId = 10 },
                new { RoleId = 4, ModulePermissionsId = 10 },
                new { RoleId = 5, ModulePermissionsId = 10 },
                new { RoleId = 6, ModulePermissionsId = 10 },
                new { RoleId = 1, ModulePermissionsId = 12 },
                new { RoleId = 1, ModulePermissionsId = 13 },
                new { RoleId = 1, ModulePermissionsId = 14 },
                new { RoleId = 2, ModulePermissionsId = 14 },
                new { RoleId = 3, ModulePermissionsId = 14 },
                new { RoleId = 4, ModulePermissionsId = 14 },
                new { RoleId = 5, ModulePermissionsId = 14 },
                new { RoleId = 6, ModulePermissionsId = 14 },
                new { RoleId = 1, ModulePermissionsId = 17 },
                new { RoleId = 1, ModulePermissionsId = 18 },
                new { RoleId = 2, ModulePermissionsId = 18 },
                new { RoleId = 3, ModulePermissionsId = 18 },
                new { RoleId = 4, ModulePermissionsId = 18 },
                new { RoleId = 5, ModulePermissionsId = 18 },
                new { RoleId = 6, ModulePermissionsId = 18 },
                new { RoleId = 1, ModulePermissionsId = 21 },
                new { RoleId = 1, ModulePermissionsId = 22 },
                new { RoleId = 2, ModulePermissionsId = 22 },
                new { RoleId = 3, ModulePermissionsId = 22 },
                new { RoleId = 4, ModulePermissionsId = 22 },
                new { RoleId = 5, ModulePermissionsId = 22 },
                new { RoleId = 6, ModulePermissionsId = 22 },
                new { RoleId = 1, ModulePermissionsId = 25 },
                new { RoleId = 1, ModulePermissionsId = 26 },
                new { RoleId = 2, ModulePermissionsId = 26 },
                new { RoleId = 3, ModulePermissionsId = 26 },
                new { RoleId = 4, ModulePermissionsId = 26 },
                new { RoleId = 5, ModulePermissionsId = 26 },
                new { RoleId = 6, ModulePermissionsId = 26 },
                new { RoleId = 1, ModulePermissionsId = 27 },
                new { RoleId = 1, ModulePermissionsId = 29 },
                new { RoleId = 2, ModulePermissionsId = 29 },
                new { RoleId = 1, ModulePermissionsId = 30 },
                new { RoleId = 1, ModulePermissionsId = 31 },
                new { RoleId = 2, ModulePermissionsId = 31 },
                new { RoleId = 3, ModulePermissionsId = 31 },
                new { RoleId = 4, ModulePermissionsId = 31 },
                new { RoleId = 5, ModulePermissionsId = 31 },
                new { RoleId = 6, ModulePermissionsId = 31 },
                new { RoleId = 1, ModulePermissionsId = 35 },
                new { RoleId = 1, ModulePermissionsId = 36 },
                new { RoleId = 1, ModulePermissionsId = 37 },
                new { RoleId = 1, ModulePermissionsId = 38 },
                new { RoleId = 1, ModulePermissionsId = 39 }
                );
        }
    }
}