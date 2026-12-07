using Microsoft.AspNetCore.Identity;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Structure;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IUserService
    {
        public Task<List<object>> GetAll();
        public Task<IdentityResult> Save(UserSaveDTO dto);
        public Task<St_UserResult> Get(string id);
        public Task<IdentityResult> Update(UserSaveDTO user,string id);
        public Task<IdentityResult> Delete(string id);

        Task<string?> Login(string email, string password);

        public Task<IList<string>?> GetRole(ApplicationUser user);
    }
}
