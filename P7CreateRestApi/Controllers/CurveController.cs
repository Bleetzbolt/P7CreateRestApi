using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Services.Interfaces;
using System.Security.Cryptography;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]s")]
    public class CurveController : ControllerBase
    {
        private string Applicant => User.Identity?.Name ?? "Anonyme";

        // TODO: Inject Curve Point service
        private readonly ICurveService _curveService;

        private readonly IGenericServices _genericServices;

        private readonly ILogger<CurveController> _logger;

        public CurveController(ICurveService curveService, ILogger<CurveController> logger, IGenericServices genericService)
        {
            _curveService = curveService;
            _logger = logger;
            _genericServices = genericService;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetAll()
        {
            //use Generic or classic service
            var curves = AppConfig.UseGenericServices ? _genericServices.GetAll<CurvePoint>() : _curveService.GetAll();

            _logger.LogInformation("HTTP 200 - Curve Collection read by {user}", Applicant);
            return Ok(curves);

        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        //[Route("validate")]
        public IActionResult Create([FromBody] CurvePoint curve)
        {
            //use Generic or classic service
            var testCurve = AppConfig.UseGenericServices ? _genericServices.Save<CurvePoint>(curve) : _curveService.Save(curve);
            var curves = AppConfig.UseGenericServices ? _genericServices.GetAll<CurvePoint>() : _curveService.GetAll();
            // TODO: check data valid and save to db, after saving return curve list

            switch (testCurve)
            {
                case UpdateResult.Success:

                    _logger.LogInformation("HTTP 201 - curve {Id} created by {user}", curve.Id, Applicant);
                    return CreatedAtAction(nameof(Read), new { id = curve.Id }, curves);

                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Fail curve {Id} created by {user}", curve.Id, Applicant);
                    return StatusCode(500);
            }


        }



        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        [Route("{id}")]
        public IActionResult Read(int id)
        {
            //use Generic or classic service
            var result = AppConfig.UseGenericServices ? _genericServices.Get<CurvePoint>(id) : _curveService.Get(id);

            switch (result.UpdateResult)
            {
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 200 - curve {Id} read by {user}", id, Applicant);
                    return Ok(result.DTO);
                case UpdateResult.NotFound:
                default:
                    _logger.LogWarning("HTTP 404 - Attempt to read curve {Id} by {user} NotFound", id, Applicant);
                    return NotFound();
            }

        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, [FromBody] CurvePoint curve)
        {
            var testCurve = AppConfig.UseGenericServices ? _genericServices.Update<CurvePoint>(id, curve) : _curveService.Update(id, curve);
            var curves = AppConfig.UseGenericServices ? _genericServices.GetAll<CurvePoint>() : _curveService.GetAll();
            // TODO: check required fields, if valid call service to update curve and return list curve

            switch (testCurve)
            {
                case UpdateResult.Success:

                    _logger.LogInformation("HTTP 200 - curve  {id} updated by {user}", curve.Id, Applicant);
                    return Ok(curves);


                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - Attempt to update curve with Id N°{Id} by {user} NotFound", id, Applicant);
                    return NotFound();

                case UpdateResult.Error:
                default:
                    _logger.LogError(
                        "HTTP 500 - Error updating curve {Id} by {user}", id, Applicant);
                    return StatusCode(500);

            }

        }



        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            var result = AppConfig.UseGenericServices ? _genericServices.Delete<CurvePoint>(id) : _curveService.Delete(id);

            switch (result)
            {
                case UpdateResult.NotFound:
                    _logger.LogWarning("HTTP 404 - curve with Id N°{Id} NotFound by {user}", id, Applicant);
                    return NotFound();
                case UpdateResult.Success:
                    _logger.LogInformation("HTTP 204 - curve with Id N°{Id} deleted by {user}", id, Applicant);
                    return NoContent();
                case UpdateResult.Error:
                default:
                    _logger.LogWarning("HTTP 500 - Attempt to delete curve with Id N°{Id} failed by {user}", id, Applicant);
                    return StatusCode(500);
            }
        }


    }

}

