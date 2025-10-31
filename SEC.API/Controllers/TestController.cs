using Microsoft.AspNetCore.Mvc;
using SEC.Domain.Contracts;
using SEC.Domain.Entities;

namespace SEC.API.Controllers
{
    // Controllers/TestController.cs
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IPhiService _phiService;

        public TestController(IPhiService phiService)
        {
            _phiService = phiService;
        }

        [HttpPost("analyze-event")]
        public async Task<IActionResult> AnalyzeTestEvent()
        {
            // ایجاد یک رویداد تستی
            var testEvent = new SystemEvent(
                eventType: "Performance",
                source: "CPU Monitor",
                rawMessage: "CPU usage reached 95% for 5 minutes. Process: sqlservr.exe",
                level: EventLevel.Warning
            );

            var result = await _phiService.AnalyzeSystemEventAsync(testEvent);

            return Ok(new
            {
                Success = true,
                Event = new
                {
                    testEvent.EventType,
                    testEvent.Source,
                    testEvent.RawMessage
                },
                Analysis = result
            });
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Service = "System Monitor with Phi"
            });
        }
    }
}
