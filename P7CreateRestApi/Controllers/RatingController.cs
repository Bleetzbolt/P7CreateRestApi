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
    public class RatingController : ControllerBase
    {
        private string Applicant => User.Identity?.Name ?? "Anonyme";
        // TODO: Inject Rating service

        public readonly IRatingService _ratingService;

        private readonly ILogger<RatingController> _logger;

        private readonly IGenericServices _genericServices;

        public RatingController(IRatingService ratingService, ILogger<RatingController> logger, IGenericServices genericServices)
        {
            _ratingService = ratingService;
            _logger = logger;
            _genericServices = genericServices;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetAll()
        {
            //use Generic or classic service
            var ratings = AppConfig.UseGenericServices ? _genericServices.GetAll<Rating>() : _ratingService.GetAll();

            _logger.LogInformation("HTTP 200 - Rating Collection read by {user}", Applicant);
            return Ok(ratings);

        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        //[Route("validate")]
        public IActionResult Create([FromBody] Rating rating)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Save<Rating>(rating) : _ratingService.Save(rating);
            var ratings = AppConfig.UseGenericServices ? _genericServices.GetAll<Rating>() : _ratingService.GetAll();

            // TODO: check data valid and save to db, after saving return rating list

            switch (result)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 201 - rating {Id} created by {user}", rating.Id, Applicant);
                    return CreatedAtAction(nameof(Read), new { id = rating.Id }, ratings);

                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Fail rating {Id} created by {user}", rating.Id, Applicant);
                    return StatusCode(500);
            }
        }




        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        [Route("{id}")]
        public IActionResult Read(int id)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Get<Rating>(id) : _ratingService.Get(id);

            switch (result.UpdateResult)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - rating {Id} read by {user}", id, Applicant);
                    return Ok(result.DTO);
                case UpdateResult.NotFound:
                default:
                    _logger.LogWarning("HTTP 404 - Attempt to read rating {Id} by {user} NotFound", id, Applicant);
                    return NotFound();
            }

        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, [FromBody] Rating rating)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Update<Rating>(id, rating) : _ratingService.Update(id, rating);
            var ratings = AppConfig.UseGenericServices ? _genericServices.GetAll<Rating>() : _ratingService.GetAll();
            // TODO: check required fields, if valid call service to update rating and return list rating

            switch (result)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - rating  {id} updated by {user}", rating.Id, Applicant);
                    return Ok(ratings);


                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - Attempt to update rating with Id N°{Id} by {user} NotFound", id, Applicant);
                    return NotFound();

                case UpdateResult.Error:
                default:
                    _logger.LogError(
                        "HTTP 500 - Error updating rating {Id} by {user}", id, Applicant);
                    return StatusCode(500);

            }

        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Delete<Rating>(id) : _ratingService.Delete(id);

            switch (result)
            {
                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - rating with Id N°{Id} NotFound by {user}", id, Applicant);
                    return NotFound();
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 204 - rating with Id N°{Id} deleted by {user}", id, Applicant);
                    return NoContent();
                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Attempt to delete rating with Id N°{Id} failed by {user}", id, Applicant);
                    return StatusCode(500);
            }

        }
    }
}