using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(
            ApplicationUser user,
            IEnumerable<string> roles);
    }
}