using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interface;
using System.Data;

namespace P7CreateRestApi.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserRepository(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
           
        }
        /*
        public User? FindByUserName(string userName)
        {
            return DbContext.Users.Where(user => user.UserName == userName)
                                  .FirstOrDefault();
        }

        public async Task<List<User>> FindAll()
        {
            return await DbContext.Users.ToListAsync();
        }
        */

        public async Task<List<ApplicationUser>> GetAll()
        {
            return await _userManager.Users.ToListAsync();

        }

        public async Task<IdentityResult> Save(ApplicationUser user,string password,string? role)
        {
           
            //Role checking
            if(string.IsNullOrWhiteSpace(role) || !await _roleManager.RoleExistsAsync(role))
            {
                return IdentityResult.Failed(
            new IdentityError
            {
                Description = $"Le rôle '{role}' n'existe pas."
            });
            }            
            
            // User creation
            
            var result= await _userManager.CreateAsync(user,password);
            if (!result.Succeeded)
                return result;
            return await _userManager.AddToRoleAsync(user, role);
           
        }

        public Task<bool> RoleExists(string? role)
        {
            return _roleManager.RoleExistsAsync(role);
        }

        public async Task<IdentityResult> SaveRole(ApplicationUser user, string role)
        {
            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!removeResult.Succeeded)
                    return removeResult;
            }

            return await _userManager.AddToRoleAsync(user, role);
        }

        public async Task<ApplicationUser?> Get(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<IdentityResult> Update(ApplicationUser user)
        {
           
            return await _userManager.UpdateAsync(user);
          
        }

        public async Task<IdentityResult> Delete(ApplicationUser user)
        {
           return await _userManager.DeleteAsync(user);
            
        }

        public async Task<ApplicationUser> FindByEmail(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<bool> CheckPassword(ApplicationUser user, string password)
        {
            return await _userManager.CheckPasswordAsync( user, password);
        }

        public async Task<IList<string>> GetRoles(ApplicationUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

    }
}