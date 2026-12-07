using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Implementation;
using P7CreateRestApi.Services;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Enums;
using Xunit;
using P7CreateRestApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace P7CreateRestApi.tests
{
    public class UserTests
    {

        [Fact]
        public async Task Test_CreateUserOk()
        {
            // Arrange
            var userSaveDTO = new UserSaveDTO
            {
                UserName = "user",
                Email = "user.mail.fr",
                FullName = "user",
                Password = "Aa123!"
            };

            var user = new ApplicationUser
            {
                UserName = userSaveDTO.UserName,
                Email = userSaveDTO.Email,
                FullName = userSaveDTO.FullName
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                    .Setup(r => r.Save(
                            It.IsAny<ApplicationUser>(), userSaveDTO.Password, "user"))
                    .ReturnsAsync(IdentityResult.Success);

            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Save(userSaveDTO);

            // Assert
            Assert.Equal(IdentityResult.Success, result);

            mockRepository.Verify(
                            r => r.Save(It.IsAny<ApplicationUser>(), userSaveDTO.Password, "user"),
                            Times.Once
                           );

        }

        [Fact]
        public async Task Test_CreateUserFailed()
        {
            // Arrange
            var userSaveDTO = new UserSaveDTO
            {
                UserName = "user",
                Email = "user.mail.fr",
                FullName = "user",
                Password = "Aa123!"
            };

            var user = new ApplicationUser
            {
                UserName = userSaveDTO.UserName,
                Email = userSaveDTO.Email,
                FullName = userSaveDTO.FullName
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                    .Setup(r => r.Save(
                            It.IsAny<ApplicationUser>(), userSaveDTO.Password, "user"))
                    .ReturnsAsync(IdentityResult.Failed(new IdentityError
                    {
                        Description = "Erreur création utilisateur"
                    }));

            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Save(userSaveDTO);

            // Assert
            Assert.False(result.Succeeded);

            mockRepository.Verify(
                            r => r.Save(It.IsAny<ApplicationUser>(), userSaveDTO.Password, "user"),
                            Times.Once
                           );

        }

        [Fact]
        public async Task Test_GetUserOk()
        {
            // Arrange
            var id = "0";

            var user = new ApplicationUser
            {
                Id = id,
                UserName = "user",
                Email = "user@mail.fr",
                FullName = "User"
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                    .Setup(r => r.Get(id))
                    .ReturnsAsync(user);

            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Get(id);

            // Assert
            Assert.NotNull(result.User);
            Assert.Equal(user.UserName, result.User.UserName);
            Assert.Equal(user.Email, result.User.Email);
            Assert.Equal(user.FullName, result.User.FullName);

            mockRepository.Verify(
                            r => r.Get(id),
                            Times.Once
                           );

        }

        [Fact]
        public async Task Test_GetUserFailed()
        {
            // Arrange
            var id = "0";

            var user = new ApplicationUser
            {
                Id = id,
                UserName = "user",
                Email = "user@mail.fr",
                FullName = "User"
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                    .Setup(r => r.Get(id))
                    .ReturnsAsync((ApplicationUser?)null);

            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Get(id);

            // Assert
            Assert.Null(result.User);
            Assert.Equal(UpdateResult.NotFound, result.UpdateResult);

            mockRepository.Verify(
                            r => r.Get(id),
                            Times.Once
                           );

        }

        [Fact]
        public async Task Test_UpdateUserOk()
        {
            // Arrange
            var id = "0";
            var role = "user";
            var userSaveDTO = new UserSaveDTO
            {
                UserName = "user",
                Email = "user.mail.fr",
                FullName = "user",
                Password = "Aa123!"
            };

            var user = new ApplicationUser
            {
                Id = id,
                UserName = userSaveDTO.UserName,
                Email = userSaveDTO.Email,
                FullName = userSaveDTO.FullName
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                    .Setup(r => r.Get(id))
                    .ReturnsAsync(user);

            mockRepository
                    .Setup(r => r.SaveRole(user, role))
                    .ReturnsAsync(IdentityResult.Success);

            mockRepository
                    .Setup(r => r.Update(It.Is<ApplicationUser>(u =>
                                        u.UserName == userSaveDTO.UserName &&
                                        u.Email == userSaveDTO.Email &&
                                        u.FullName == userSaveDTO.FullName)))
                    .ReturnsAsync(IdentityResult.Success);



            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Update(userSaveDTO, id);

            // Assert
            Assert.Equal(IdentityResult.Success, result);
            mockRepository.Verify(r =>
                                    r.Get(id),
                                Times.Once
            );
            mockRepository.Verify(r =>
                            r.Update(It.Is<ApplicationUser>(u =>
                                            u.UserName == userSaveDTO.UserName &&
                                            u.Email == userSaveDTO.Email &&
                                            u.FullName == userSaveDTO.FullName)),
                            Times.Once
            );

        }

        [Fact]
        public async Task Test_UpdateUserFailed()
        {
            // Arrange
            var id = "0";
            var role = "user";
            var userSaveDTO = new UserSaveDTO
            {
                UserName = "user",
                Email = "user.mail.fr",
                FullName = "user",
                Password = "Aa123!"
            };

            var user = new ApplicationUser
            {
                Id = id,
                UserName = userSaveDTO.UserName,
                Email = userSaveDTO.Email,
                FullName = userSaveDTO.FullName
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                    .Setup(r => r.Get(id))
                    .ReturnsAsync((ApplicationUser?)null);

            mockRepository
                    .Setup(r => r.SaveRole(user, role))
                    .ReturnsAsync(IdentityResult.Success);

            mockRepository
                    .Setup(r => r.Update(It.Is<ApplicationUser>(u =>
                                        u.UserName == userSaveDTO.UserName &&
                                        u.Email == userSaveDTO.Email &&
                                        u.FullName == userSaveDTO.FullName)))
                    .ReturnsAsync(IdentityResult.Success);



            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Update(userSaveDTO, id);

            // Assert
            Assert.False(result.Succeeded);
            Assert.Equal($"le user '{id}' n'existe pas.", result.Errors.First().Description);

            mockRepository.Verify(r =>
                                    r.Get(id),
                                Times.Once
            );
            mockRepository.Verify(r =>
                            r.Update(It.Is<ApplicationUser>(u =>
                                            u.UserName == userSaveDTO.UserName &&
                                            u.Email == userSaveDTO.Email &&
                                            u.FullName == userSaveDTO.FullName)),
                            Times.Never
            );

        }

        [Fact]
        public async Task Test_DeleteUserOk()
        {
            // Arrange
            var id = "0";

            var user = new ApplicationUser
            {
                Id = id,
                UserName = "user",
                Email = "user@mail.fr",
                FullName = "User"
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                   .Setup(r => r.Get(id))
                   .ReturnsAsync(user);


            mockRepository
                    .Setup(r => r.Delete(user))
                    .ReturnsAsync(IdentityResult.Success);

            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Delete(id);

            // Assert
            Assert.Equal(IdentityResult.Success, result);

            mockRepository.Verify(
                            r => r.Get(id),
                            Times.Once
                           );
            mockRepository.Verify(
                            r => r.Delete(user),
                            Times.Once
                           );

        }


        [Fact]
        public async Task Test_DeleteUserFailed()
        {
            // Arrange
            var id = "0";

            var user = new ApplicationUser
            {
                Id = id,
                UserName = "user",
                Email = "user@mail.fr",
                FullName = "User"
            };


            var mockRepository = new Mock<IUserRepository>();
            var mockTokenRepository = new Mock<ITokenService>();

            mockRepository
                   .Setup(r => r.Get(id))
                   .ReturnsAsync((ApplicationUser?)null);
            

            var service = new UserService(mockRepository.Object, mockTokenRepository.Object);

            // Act
            var result = await service.Delete(id);

            // Assert
            Assert.False(result.Succeeded);
            Assert.Equal($"le user '{id}' n'existe pas.", result.Errors.First().Description);

            mockRepository.Verify(
                            r => r.Get(id),
                            Times.Once
                           );
            mockRepository.Verify(
                            r => r.Delete(user),
                            Times.Never
                           );



        }
    }
}
