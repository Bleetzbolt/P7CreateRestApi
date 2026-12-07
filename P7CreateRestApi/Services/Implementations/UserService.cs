using Microsoft.AspNetCore.Identity;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Data;

namespace P7CreateRestApi.Services.Implementations
{
    public class UserService : IUserService
    {

        private readonly ITokenService _tokenService;
        public readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;

            _tokenService = tokenService;
        }
        public async Task<List<object>> GetAll()
        {
            var users = await _userRepository.GetAll();
            var userList = new List<object>();
            foreach (var u in users)
            {
                userList.Add(new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.FullName,
                    Roles = await GetRole(u)
                });
            }
            ;
            return userList;
        }

        public async Task<IdentityResult> Save(UserSaveDTO dto)
        {
            string? role = "user"; // dto.Role.Trim();

            //Role checking
            /*
            if (!await _userRepository.RoleExists(role))
            {
                return IdentityResult.Failed(
            new IdentityError
            {
                Description = $"Le rôle '{role}' n'existe pas."
            });
            }
            */

            var user = new ApplicationUser
            {
                UserName = dto.UserName?.Trim(),
                Email = dto.Email?.Trim(),
                FullName = dto.FullName?.Trim()

            };
            return await _userRepository.Save(user, dto.Password, role);

        }

        public async Task<St_UserResult> Get(string id)
        {
            ApplicationUser? user = await _userRepository.Get(id);

            if (user == null)
            {
                return new St_UserResult
                {
                    UpdateResult = UpdateResult.NotFound
                };
            }

            St_UserResult userResult = new()
            {
                User = new()
                {
                    Email = user.Email,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Role = await GetRole(user)
                },
                UpdateResult = UpdateResult.Success

            };


            return userResult;
        }

        public async Task<IdentityResult> Update(UserSaveDTO userSaveDTO, string id)
        {
            //Role checking
            /*
            if (string.IsNullOrWhiteSpace(userSaveDTO.Role) || !await _userRepository.RoleExists(userSaveDTO.Role))
            {
                return IdentityResult.Failed(
                                             new IdentityError
                                             {
                                                 Description = $"Le rôle '{userSaveDTO.Role}' n'existe pas."
                                             });
            }*/

            //user checking
            var user = await _userRepository.Get(id);

            if (user != null)
            {
                user.UserName = userSaveDTO.UserName;
                user.Email = userSaveDTO.Email;
                user.FullName = userSaveDTO.FullName;
                
                var updateUser = await _userRepository.Update(user);
                if (updateUser.Succeeded)
                {
                    return await _userRepository.SaveRole(user, "user");
                 
                }
                else
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = $"The attempt to update user '{userSaveDTO.UserName}' failed. "
                        }
                        );
            }

            else
                return IdentityResult.Failed(new IdentityError
                {
                    Description = $"le user '{id}' n'existe pas."
                });
        }

        public async Task<IdentityResult> Delete(string id)
        {
            var user = await _userRepository.Get(id);
            if (user != null)
            {
                return await _userRepository.Delete(user);
            }
            return IdentityResult.Failed(new IdentityError
            {
                Description = $"le user '{id}' n'existe pas."
            });
        }

        public async Task<string?> Login(string email, string password)
        {
            // Recherche de l'utilisateur
            var user = await _userRepository.FindByEmail(email);

            if (user == null)
            {
                return null;
            }

            // Vérification du mot de passe
            var passwordValid = await _userRepository.CheckPassword(user, password);

            if (!passwordValid)
            {
                return null;
            }

            // Récupération des rôles
            var roles = await GetRole(user);

            // Génération du JWT
            return _tokenService.GenerateToken(user, roles);
        }
        public async Task<IList<string>?> GetRole(ApplicationUser user)
        {
            IList<string>? roleList = await _userRepository.GetRoles(user);
            return roleList;
        }

    }
}
