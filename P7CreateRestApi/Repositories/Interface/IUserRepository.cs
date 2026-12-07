using Microsoft.AspNetCore.Identity;
using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories.Interface
{
    public interface IUserRepository
    {
        public Task<List<ApplicationUser>> GetAll();
        public Task<IdentityResult> Save(ApplicationUser user, string password, string? role);
        public Task<bool> RoleExists(string? role);
        public Task<IdentityResult> SaveRole(ApplicationUser user, string role);
        public Task<ApplicationUser?> Get(string id);
        public Task<IdentityResult> Update(ApplicationUser user);
        public Task<IdentityResult> Delete(ApplicationUser user);
        public Task<ApplicationUser> FindByEmail(string email);
        public Task<bool> CheckPassword(ApplicationUser user, string password);
        public Task<IList<string>> GetRoles(ApplicationUser user);



    }
}
