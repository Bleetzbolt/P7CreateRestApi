using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Net.WebSockets;
using System.Security.Cryptography;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]s")]
    public class UserController : ControllerBase
    {
        private string Applicant => User.Identity?.Name ?? "Anonyme";
        private readonly IUserService _userService;

        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        //[Route("list")]
        public async Task<IActionResult> GetAll()
        {
            List<object> userList = await _userService.GetAll();

            
            _logger.LogInformation("HTTP 200 - User Collection read by {user}", Applicant);

            return Ok(userList);

        }
        
        [HttpPost]
        //[Route("add")]
        public async Task<IActionResult> Save([FromBody] UserSaveDTO dto)
        {
            var identityResult = await _userService.Save(dto);

            if (identityResult.Succeeded)
            {
                _logger.LogInformation("HTTP 201 - User {Id} created by {user}", dto.UserName, Applicant);
                return Ok(identityResult);
            }
            else
            {
                _logger.LogInformation("HTTP 400 - User {Id} attempt to be created by {user}", dto.UserName, Applicant);
                return BadRequest(identityResult.Errors);
            }
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            St_UserResult userResult = await _userService.Get(id);
            switch (userResult.UpdateResult)
            {
                case UpdateResult.Success:
                    if (userResult.User != null)
                    {

                        _logger.LogInformation("HTTP 200 - User {Id} read by {user}", id, Applicant);
                        return Ok(userResult.User);
                    }
                    else
                        return NotFound();


                case UpdateResult.NotFound:
                default:
                    _logger.LogInformation("HTTP 401 - User {Id} not found by {user}", id, Applicant);

                    return NotFound();
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromBody] UserSaveDTO user,string id)
        {
            // TODO: check required fields, if valid call service to update User and return User list

            var result = await _userService.Update(user, id);

            if (result.Succeeded)
            {
                _logger.LogInformation("HTTP 200 - User {user} Updated by {Applicant}", user, Applicant);
                return Ok(result);
            }
            _logger.LogInformation("HTTP 404 - User {user} attempt to be updated by {Applicant} not found", user, Applicant);
            return NotFound();
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(string id)
        {

            var result = await _userService.Delete(id);
            if (result.Succeeded)
            {
                _logger.LogInformation("HTTP 200 - User {Id} deleted by {user}", id, Applicant);
                return Ok(result);
            }
            _logger.LogWarning("HTTP 404 - User {Id} attempt to be deleted by {user} not found", id, Applicant);
            return NotFound();
        }
        /*
        [HttpGet]
        [Route("api/[controller]s/secure/article-details")]
        public async Task<ActionResult<List<User>>> GetAllUserArticles()
        {
            return Ok();
        }
        */
    }
}