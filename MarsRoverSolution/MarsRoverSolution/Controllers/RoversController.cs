using MarsRoverSolution.Models;
using MarsRoverSolution.Services;
using Microsoft.AspNetCore.Mvc;

namespace MarsRoverSolution.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoversController : ControllerBase
    {
        private readonly IRoverService _roverService;
        private readonly IInputParserService _inputParser;

        public RoversController(IRoverService roverService, IInputParserService inputParser)
        {
            _roverService = roverService;
            _inputParser = inputParser;
        }

        [HttpPost("execute")]
        public ActionResult<RoverResult> Execute([FromBody] RoverRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new ErrorResponse("Invalid request", "Request body cannot be null."));
                }

                if (request.Plateau == null)
                {
                    return BadRequest(new ErrorResponse("Invalid request", "Plateau is required."));
                }

                if (request.Rovers == null || request.Rovers.Count == 0)
                {
                    return BadRequest(new ErrorResponse("Invalid request", "At least one rover is required."));
                }

                var results = _roverService.ExecuteCommands(request.Plateau, request.Rovers);
                return Ok(new RoverResult(results));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ErrorResponse("Invalid input", ex.Message));
            }
       
        }

        [HttpPost("simulate")]
        public ActionResult<RoverResult> Simulate([FromBody] SimulateRequest request)
        {
            try
            {
                Plateau plateau;
                List<RoverInput> rovers;

                // Support both multiline input string and typed JSON
                if (!string.IsNullOrWhiteSpace(request.Input))
                {
                    // Parse multiline input
                    (plateau, rovers) = _inputParser.ParseMultilineInput(request.Input);
                }
                else if (request.Plateau != null && request.Rovers != null)
                {
                    // Use typed JSON payload
                    plateau = request.Plateau;
                    rovers = request.Rovers;
                }
                else
                {
                    return BadRequest(new ErrorResponse(
                        "Invalid request",
                        "Either provide 'input' (multiline string) or both 'plateau' and 'rovers' (typed JSON)."));
                }

                var results = _roverService.ExecuteCommands(plateau, rovers);
                return Ok(new RoverResult(results));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ErrorResponse("Invalid input", ex.Message));
            }
         
        }
    }
}
