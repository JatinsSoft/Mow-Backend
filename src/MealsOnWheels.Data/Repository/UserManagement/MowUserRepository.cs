using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.UserManagement;
using Microsoft.EntityFrameworkCore;
namespace MealsOnWheels.Data.Repository.UserManagement
{
    public class MowUserRepository : MowRepository<SystemUser>, IMowUserRepository
    {
        private readonly MowContext _context;

        public MowUserRepository(MowContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public async Task<UserDetailDto> GetUserDataById(RequestIdDto data, CancellationToken ct)
        {
            var user = await (from su in _context.SystemUsers
                              join admn in _context.AdministrationAccounts on su.Id equals admn.Id
                              join userRole in _context.SystemUserroles1 on su.Id equals userRole.SystemUserId
                              join roles in _context.SystemUserroles on userRole.SystemUserroleId equals roles.Id
                              where su.Id == data.Id
                              select new UserDetailDto
                              {
                                  UserId = admn.UserId,
                                  Id = data.Id,
                                  FullName = admn.FullName,
                                  Email = su.Name,
                                  RoleId = roles.Id,
                                  Role = roles.Name,
                                  IsActive = su.Active,
                                  Password = admn.StorePassword,
                                  CreationDate = su.CreatedDate,
<<<<<<< HEAD
                                  SSOEmail = su.SSOEmail
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                              }).FirstOrDefaultAsync(ct);

            return user ?? new UserDetailDto();
        }
        public async Task<long> CreateNewUser(UserDetailDto userRequestDataDto, CancellationToken ct)
        {
            bool isUserExist = await _context.SystemUsers.AnyAsync(u => (u.Name ?? string.Empty).ToLower() == (userRequestDataDto.Email ?? string.Empty).ToLower(), ct);
            if (isUserExist)
            {
                return -1;  // -1 to signify a duplicate email error
            }

            SystemUser systemUser = new()
            {
                Name = userRequestDataDto.Email,
                Password = userRequestDataDto.Password,
                Blocked = false,
                Active = true,
                FailedLogins = 0,
                WebServiceUser = false,
                IsAnonymous = false,
                CreatedDate = DateTime.Now,
                SystemChangedBy = userRequestDataDto.SystemChangedBy,
<<<<<<< HEAD
                SystemOwner = userRequestDataDto.SystemChangedBy,
                SSOEmail=userRequestDataDto.SSOEmail ?? ""
=======
                SystemOwner = userRequestDataDto.SystemChangedBy
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            };
            await _context.AddAsync(systemUser, ct);
            await _context.SaveChangesAsync(ct);

            AdministrationAccount administrationAccount = new()
            {
                Id = systemUser.Id,
                FullName = userRequestDataDto.FullName,
                Email = userRequestDataDto.Email,
                IsLocalUser = false,
                StorePassword = userRequestDataDto.Password,
                CreatedDate = DateTime.Now,
<<<<<<< HEAD
                UserStatus = true,
                SSOEmail=userRequestDataDto.SSOEmail ?? ""
=======
                UserStatus = true
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            };
            await _context.AddAsync(administrationAccount, ct);
            await _context.SaveChangesAsync(ct);

            if (userRequestDataDto.RoleId > 0)
            {
                SystemUserrole1 mappedRole = new()
                {
                    SystemUserId = systemUser.Id,
                    SystemUserroleId = (long)userRequestDataDto.RoleId
                };
                await _context.AddAsync(mappedRole, ct);
                await _context.SaveChangesAsync(ct);
            }

            return systemUser.Id;
        }

        public async Task<int> UpdateUserData(UserDetailDto userData, CancellationToken ct)
        {
            var existingUserWithEmail = await _context.SystemUsers.FirstOrDefaultAsync(u => u.Id != userData.Id &&
                                (u.Name ?? string.Empty).ToLower() == (userData.Email ?? string.Empty).ToLower(), ct);

            if (existingUserWithEmail != null)
            {
                return -1;
            }
            var existingUser = await _context.SystemUsers.FindAsync(new object[] { userData.Id }, ct);
            if (existingUser == null)
            {
                return 0;
            }
            existingUser.Name = userData.Email;
            existingUser.Password = userData.Password;
            existingUser.SystemChangedBy = userData.SystemChangedBy;
            existingUser.Active = userData.IsActive;
<<<<<<< HEAD
            existingUser.SSOEmail = userData.SSOEmail ?? "";
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            _context.Entry(existingUser).State = EntityState.Modified;
            var adminAccount = await _context.AdministrationAccounts
                .FirstOrDefaultAsync(a => a.Id == userData.Id, ct);
            if (adminAccount != null)
            {
                adminAccount.FullName = userData.FullName;
                adminAccount.Email = userData.Email;
                adminAccount.StorePassword = userData.Password;
                adminAccount.UserStatus = userData.IsActive;
<<<<<<< HEAD
                adminAccount.SSOEmail = userData.SSOEmail ?? "";
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                _context.Entry(adminAccount).State = EntityState.Modified;
            }
            if (userData.RoleId > 0)
            {
                var existingRole = await _context.SystemUserroles1
                    .FirstOrDefaultAsync(r => r.SystemUserId == userData.Id, ct);

                if (existingRole != null)
                {
                    if (existingRole.SystemUserroleId != userData.RoleId)
                    {
                        _context.SystemUserroles1.Remove(existingRole);
                        var newRole = new SystemUserrole1
                        {
                            SystemUserId = userData.Id,
                            SystemUserroleId = (long)userData.RoleId
                        };
                        await _context.SystemUserroles1.AddAsync(newRole, ct);
                    }
                }
                else
                {
                    var newRole = new SystemUserrole1
                    {
                        SystemUserId = userData.Id,
                        SystemUserroleId = (long)userData.RoleId
                    };
                    await _context.SystemUserroles1.AddAsync(newRole, ct);
                }
            }
            return await _context.SaveChangesAsync(ct);
        }
        public async Task<(IList<UserDetailDto>, PaginationInformation)> GetFilteredUsers(PaginationRequest paginationRequestDto, bool isActive, string search, CancellationToken ct)
        {
            var query = BuildUserSearchQuery(search, isActive);
            var totalRecords = await query.CountAsync(ct);
            var paginationInfo = new PaginationInformation(totalRecords, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInfo);
        }
        private IQueryable<UserDetailDto> BuildUserSearchQuery(string search, bool isActive)
        {
            var query = from user in _context.SystemUsers
                        join account in _context.AdministrationAccounts on user.Id equals account.Id
                        join userRole in _context.SystemUserroles1 on user.Id equals userRole.SystemUserId
                        join role in _context.SystemUserroles on userRole.SystemUserroleId equals role.Id
                        orderby account.FullName
                        select new UserDetailDto
                        {
                            UserId = account.UserId,
                            Id = user.Id,
                            FullName = account.FullName,
                            Email = user.Name,
                            RoleId = role.Id,
                            Role = role.Name,
                            IsActive = user.Active,
                            Password = account.StorePassword,
<<<<<<< HEAD
                            CreationDate = user.CreatedDate,
                            SSOEmail= user.SSOEmail
=======
                            CreationDate = user.CreatedDate
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                        };

            if (isActive)
            {
                query = query.Where(u => u.IsActive == true);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var trimmedSearch = search.Trim();
                query = query.Where(u =>
                    (u.FullName ?? string.Empty).Contains(trimmedSearch) ||
                    (u.Email ?? string.Empty).Contains(trimmedSearch));
            }
            return query;
        }


        public async Task<bool> DeactivateUserData(long id, CancellationToken ct)
        {
            var user = await _context.SystemUsers.FindAsync([id], ct);
            if (user == null) return false;
            user.Active = false;
            _context.SystemUsers.Update(user);
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<List<RoleDto>> GetRolesAsync(CancellationToken ct)    
        {
            return await _context.SystemUserroles
                .Where(r => !string.IsNullOrEmpty(r.Name))
                .Select(r => new RoleDto { RoleId = r.Id, Name = r.Name! })
                .ToListAsync(ct);
        }

        public async Task<RoleModulePermissionDto> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission, CancellationToken ct)
        {
            try
            {
                var roleModulePermissionDto = await _context.SystemUserroles
                                             .Where(r => r.Id == RoleModulePermission.RoleId)
                                             .Select(r => new RoleModulePermissionDto
                                             {
                                                 Name = r.Name ?? string.Empty,
                                                 Modules = (
                                                        from mpr in _context.ModulePermissionRole
                                                        join mp in _context.ModulePermission on mpr.ModulePermissionId equals mp.Id
                                                        join m in _context.Module on mp.ModuleId equals m.Id
                                                        join p in _context.Permission on mp.PermissionId equals p.Id
                                                        where mpr.RoleId == r.Id
                                                        group p by new { m.Id, m.Name } into g
                                                        select new ModuleDataDto
                                                        {
                                                            Name = g.Key.Name,
                                                            Permissions = g.Select(p => new PermissionDataDto
                                                            {
                                                                Name = p.Name,
                                                                IsPermissionSelected = true
                                                            }).ToList()
                                                        }
                                                        ).ToList()
                                             })
                                            .FirstOrDefaultAsync(ct);
                if (roleModulePermissionDto == null)
                {
                    return new RoleModulePermissionDto() ;
                }

                return roleModulePermissionDto;
            }
            catch (Exception ex)
            {

                throw new InvalidOperationException($"Error retrieving module permissions for Role.", ex);

            }
        }

    }

    
}



