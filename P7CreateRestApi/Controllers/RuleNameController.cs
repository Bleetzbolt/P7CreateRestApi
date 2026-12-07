using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]s")]
    public class RuleNameController : ControllerBase
    {
        private string Applicant => User.Identity?.Name ?? "Anonyme";
        // TODO: Inject RuleName service
        public readonly IRuleNameService _ruleNameService;

        private readonly ILogger<RuleNameController> _logger;

        private readonly IGenericServices _genericServices;

        public RuleNameController(IRuleNameService ruleNameService, ILogger<RuleNameController> logger, IGenericServices genericServices)
        {
            _ruleNameService = ruleNameService;
            _logger = logger;
            _genericServices = genericServices;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetAll()
        {
            var ratings = AppConfig.UseGenericServices ? _genericServices.GetAll<RuleName>() : _ruleNameService.GetAll();

            _logger.LogInformation("HTTP 200 - RuleName Collection read by {user}", Applicant);
            return Ok(_ruleNameService.GetAll());

        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        //[Route("validate")]
        public IActionResult Create([FromBody] RuleName ruleName)
        {

            var result = AppConfig.UseGenericServices ? _genericServices.Save<RuleName>(ruleName) : _ruleNameService.Save(ruleName);
            var ratings = AppConfig.UseGenericServices ? _genericServices.GetAll<RuleName>() : _ruleNameService.GetAll();
            // TODO: check data valid and save to db, after saving return ruleName list

            switch (result)
            {
                case UpdateResult.Success:
                    var ruleNames = _ruleNameService.GetAll();
                    _logger.LogInformation("HTTP 201 - ruleName {Id} created by {user}", ruleName.Id, Applicant);
                    return CreatedAtAction(nameof(Read), new { id = ruleName.Id }, ruleNames);

                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Fail ruleName {Id} created by {user}", ruleName.Id, Applicant);
                    return StatusCode(500);
            }


        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        [Route("{id}")]
        public IActionResult Read(int id)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Get<RuleName>(id) : _ruleNameService.Get(id);


            switch (result.UpdateResult)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - ruleName {Id} read by {user}", id, Applicant);
                    return Ok(result.DTO);
                case UpdateResult.NotFound:
                default:
                    _logger.LogWarning("HTTP 404 - Attempt to read ruleName {Id} by {user} NotFound", id, Applicant);
                    return NotFound();
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, [FromBody] RuleName ruleName)
        {

            var result = AppConfig.UseGenericServices ? _genericServices.Update<RuleName>(id, ruleName) : _ruleNameService.Update(id, ruleName);
            var ruleNames = AppConfig.UseGenericServices ? _genericServices.GetAll<RuleName>() : _ruleNameService.GetAll();

            // TODO: check required fields, if valid call service to update ruleName and return list ruleName

            switch (result)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - ruleName  {id} updated by {user}", ruleName.Id, Applicant);
                    return Ok(ruleNames);


                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - Attempt to update ruleName with Id N°{Id} by {user} NotFound", id, Applicant);
                    return NotFound();

                case UpdateResult.Error:
                default:
                    _logger.LogError(
                        "HTTP 500 - Error updating ruleName {Id} by {user}", id, Applicant);
                    return StatusCode(500);

            }
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Delete<RuleName>(id) : _ruleNameService.Delete(id);


            switch (result)
            {
                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - ruleName with Id N°{Id} NotFound by {user}", id, Applicant);
                    return NotFound();
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 204 - ruleName with Id N°{Id} deleted by {user}", id, Applicant);
                    return NoContent();
                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Attempt to delete ruleName with Id N°{Id} failed by {user}", id, Applicant);
                    return StatusCode(500);
            }
        }


    }
}
