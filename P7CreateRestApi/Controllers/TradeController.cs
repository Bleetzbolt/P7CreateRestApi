using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Services.Interfaces;
using System.Diagnostics;
using System.Security.Cryptography;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]s")]
    public class TradeController : ControllerBase
    {
        private string Applicant => User.Identity?.Name ?? "Anonyme";
        // TODO: Inject Trade service
        public readonly ITradeService _tradeService;

        public readonly ILogger<RuleNameController> _logger;

        public readonly IGenericServices _genericServices;

        public TradeController(ITradeService tradeService, ILogger<RuleNameController> logger, IGenericServices genericServices)
        {
            _tradeService = tradeService;
            _logger = logger;
            _genericServices = genericServices;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetAll()
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.GetAll<Trade>() : _tradeService.GetAll();

            _logger.LogInformation("HTTP 200 - Trade Collection read by {user}", Applicant);
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        //[Route("validate")]
        public IActionResult Create([FromBody] Trade trade)
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.Save<Trade>(trade) : _tradeService.Save(trade);
            var trades = AppConfig.UseGenericServices ? _genericServices.GetAll<Trade>() : _tradeService.GetAll();

            // TODO: check data valid and save to db, after saving return trade list

            switch (result)
            {
                case UpdateResult.Success:

                    _logger.LogInformation("HTTP 201 - trade {Id} created by {user}", trade.Id, Applicant);
                    return CreatedAtAction(nameof(Read), new { id = trade.Id }, trades);

                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Fail trade {Id} created by {user}", trade.Id, Applicant);
                    return StatusCode(500);
            }

        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        [Route("{id}")]
        public IActionResult Read(int id)
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.Get<Trade>(id) : _tradeService.Get(id);


            switch (result.UpdateResult)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - trade {Id} read by {user}", id, Applicant);
                    return Ok(result.DTO);
                case UpdateResult.NotFound:
                default:
                    _logger.LogWarning("HTTP 404 - Attempt to read trade {Id} by {user} NotFound", id, Applicant);
                    return NotFound();
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, [FromBody] Trade trade)
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.Update<Trade>(id, trade) : _tradeService.Update(id, trade);
            var trades = AppConfig.UseGenericServices ? _genericServices.GetAll<Trade>() : _tradeService.GetAll();
            // TODO: check required fields, if valid call service to update trade and return list trade

            switch (result)
            {
                case UpdateResult.Success:

                    _logger.LogInformation("HTTP 200 - trade  {id} updated by {user}", trade.Id, Applicant);
                    return Ok(trades);


                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - Attempt to update trade with Id N°{Id} by {user} NotFound", id, Applicant);
                    return NotFound();

                case UpdateResult.Error:
                    _logger.LogError(
                        "HTTP 500 - Error updating trade {Id} by {user}", id, Applicant);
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
            var result = AppConfig.UseGenericServices ? _genericServices.Delete<Trade>(id) : _tradeService.Delete(id);

            switch (result)
            {
                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - trade with Id N°{Id} NotFound by {user}", id, Applicant);
                    return NotFound();
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 204 - trade with Id N°{Id} deleted by {user}", id, Applicant);
                    return NoContent();
                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Attempt to delete trade with Id N°{Id} failed by {user}", id, Applicant);
                    return StatusCode(500);
            }
        }

    }
}
