using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.Entities.UserManagement;
using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Login;
using MealsOnWheels.Shared.DTO.UserManagement;
using Microsoft.EntityFrameworkCore;

namespace MealsOnWheels.Data.Repository.UserManagement
{
    public class LoginRepository : MowRepository<SystemUser>, ILoginRepository
    {
        private readonly MowContext _context;
        
        public LoginRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;

        public async Task<UserLoginRequestDto> GetUserLogin(UserLoginDto userLogin, CancellationToken ct)
        {
                var user = await (from su in _context.SystemUsers
                           join admn in _context.AdministrationAccounts on su.Id equals admn.Id
                           where su.Name.ToLower() == userLogin.EmailId.ToLower() && admn.StorePassword == userLogin.Password && su.Active == true && admn.UserStatus == true
                                  select new UserLoginRequestDto
                           {
                               Email = su.Name ?? string.Empty, // Ensure non-null assignment
                               Password = admn.StorePassword ?? string.Empty // Ensure non-null assignment
                           }).FirstOrDefaultAsync();
                return user; // Return null if no match is found
        }

        public async Task<UserResponseDataDto> GetUserData(UserLoginDto userLogin, CancellationToken ct)
        {
            var user = await (from su in _context.SystemUsers
                       join admn in _context.AdministrationAccounts on su.Id equals admn.Id
                       join userRole in _context.SystemUserroles1 on su.Id equals userRole.SystemUserId
                       join roles in _context.SystemUserroles on userRole.SystemUserroleId equals roles.Id
                       where su.Name.ToLower() == userLogin.EmailId.ToLower() && admn.StorePassword == userLogin.Password && su.Active == true && admn.UserStatus == true
                       select new UserResponseDataDto
                       {
                           UserId = su.Id,
                           FullName = admn.FullName,
                           Email = su.Name,
                           Roles = new List<RoleDto>
                           {
                              new RoleDto
                              {
                                  
                                  RoleId = roles.Id,
                                  Name = roles.Name
                              }
                           }
                       }).FirstOrDefaultAsync(); ;
            return user; // Return null if no match is found
        }

        public async Task<UserResponseDataDto> GetUserByEmail(string email, CancellationToken ct)
        {
            var user = await (from su in _context.SystemUsers
                       join admn in _context.AdministrationAccounts on su.Id equals admn.Id
                       where su.Name == email
                       select new UserResponseDataDto
                       {
                           UserId = su.Id,
                           FullName = admn.FullName,
                           Email = su.Name,
                           Roles = null
                       }).FirstOrDefaultAsync(); ;
            return user; // Return null if no match is found
        }
<<<<<<< HEAD
        public async Task<UserResponseDataDto> GetUserBySSOEmail(string ssoemail, CancellationToken ct)
        {
            var user = await (from su in _context.SystemUsers
                              join admn in _context.AdministrationAccounts on su.Id equals admn.Id
                              join userRole in _context.SystemUserroles1 on su.Id equals userRole.SystemUserId
                              join roles in _context.SystemUserroles on userRole.SystemUserroleId equals roles.Id
                              where su.SSOEmail.ToLower() == ssoemail.ToLower() && su.Active == true && admn.UserStatus == true
                              select new UserResponseDataDto
                              {
                                  UserId = su.Id,
                                  FullName = admn.FullName,
                                  Email = su.Name,
                                  Roles = new List<RoleDto>
                           {
                              new RoleDto
                              {

                                  RoleId = roles.Id,
                                  Name = roles.Name
                              }
                           }
                              }).FirstOrDefaultAsync(); ;
            return user; // Return null if no match is found
        }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

        async Task<int> ILoginRepository.UpdateWithAudit(UserLogin entity, CancellationToken ct)
        {
            var userLogin = await GetFirstOrDefault(m => m.Id == entity.Id, ct);
            _context.Entry(userLogin).OriginalValues.SetValues(userLogin);
            _context.Entry(userLogin).CurrentValues.SetValues(entity);
            return await Update(userLogin, ct);
        }
    }
}