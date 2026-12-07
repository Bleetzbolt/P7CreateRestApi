using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Services.Interfaces;
using P7CreateRestApi.Structure;
using System.Security.Cryptography;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]s")]
    public class BidController : ControllerBase
    {


        private string Applicant => User.Identity?.Name ?? "Anonyme";

        private readonly IBidService _bidService;

        private readonly IGenericServices _genericServices;

        private readonly ILogger<BidController> _logger;


        public BidController(IBidService bidService, ILogger<BidController> logger, IGenericServices genericServices)
        {
            _bidService = bidService;
            _logger = logger;
            _genericServices = genericServices;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        //[Route("validate")]
        public IActionResult GetAll()
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.GetAll<Bid>() : _bidService.GetAll();

            _logger.LogInformation("HTTP 200 - Bid Collection read by {user}", Applicant);
            return Ok(result);

        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        //[Route("validate")]
        public IActionResult Create([FromBody] Bid bid)
        {
            //use Generic or classic service
            var testBid = AppConfig.UseGenericServices ? _genericServices.Save<Bid>(bid) : _bidService.Save(bid);
            var bids = AppConfig.UseGenericServices ? _genericServices.GetAll<Bid>() : _bidService.GetAll();

            // TODO: check data valid and save to db, after saving return bid list

            switch (testBid)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 201 - Bid {Id} created by {user}", bid.Id, Applicant);
                    return CreatedAtAction(nameof(Read), new { id = bid.Id }, bids);

                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Fail Bid {Id} created by {user}", bid.Id, Applicant);
                    return StatusCode(500);
            }

        }



        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        [Route("{id}")]
        public IActionResult Read(int id)
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.Get<Bid>(id) : _bidService.Get(id);


            switch (result.UpdateResult)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - Bid {Id} read by {user}", id, Applicant);
                    return Ok(result.DTO);
                case UpdateResult.NotFound:
                default:
                    _logger.LogWarning("HTTP 404 - Attempt to read Bid {Id} by {user} NotFound", id, Applicant);
                    return NotFound();
            }


        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, [FromBody] Bid bid)
        {

            // TODO: check required fields, if valid call service to update Bid and return list Bid

            //use Generic or classic service
            var testBid = AppConfig.UseGenericServices ? _genericServices.Update<Bid>(id, bid) : _bidService.Update(id, bid);
            var bids = AppConfig.UseGenericServices ? _genericServices.GetAll<Bid>() : _bidService.GetAll();

            switch (testBid)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - Bid  {id} updated by {user}", bid.Id, Applicant);
                    return Ok(bids);


                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - Attempt to update Bid with Id N°{Id} by {user} NotFound", id, Applicant);
                    return NotFound();

                case UpdateResult.Error:
                    _logger.LogError(
                        "HTTP 500 - Error updating Bid {Id} by {user}", id, Applicant);
                    return StatusCode(500);


                default:
                    return StatusCode(500);
            }
        }



        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            //use Generic or classic service
            var testBid = AppConfig.UseGenericServices ? _genericServices.Delete<Bid>(id) : _bidService.Delete(id);

            switch (testBid)
            {
                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - Bid with Id N°{Id} NotFound by {user}", id, Applicant);
                    return NotFound();
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 204 - Bid with Id N°{Id} deleted by {user}", id, Applicant);
                    return NoContent();
                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Attempt to delete Bid with Id N°{Id} failed by {user}", id, Applicant);
                    return StatusCode(500);
            }


        }
    }
}