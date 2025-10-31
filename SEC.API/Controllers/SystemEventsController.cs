using MediatR;
using Microsoft.AspNetCore.Mvc;
using SEC.Shred.Dtos;

namespace SEC.API.Controllers
{
    // Controllers/SystemEventsController.cs
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SystemEventsController : ControllerBase
    {
        private readonly ISender _sender;

        public SystemEventsController(ISender sender)
        {
            _sender = sender;
        }

        /// <summary>
        /// دریافت رویدادهای real-time سیستم
        /// </summary>
        /// <param name="maxEvents">حداکثر تعداد رویدادها (پیش‌فرض: ۵۰)</param>
        /// <returns>لیست رویدادهای تحلیل شده</returns>
        /// <response code="200">دریافت موفق رویدادها</response>
        /// <response code="400">خطا در پردازش درخواست</response>
        [HttpGet("realtime")]
        [ProducesResponseType(typeof(List<SystemEventDto>), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 400)]
        public async Task<IActionResult> GetRealTimeEvents([FromQuery] int maxEvents = 50)
        {
            var result = await _sender.Send(new GetRealTimeEventsQuery(maxEvents));
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        /// <summary>
        /// تحلیل یک رویداد خاص با استفاده از Phi AI
        /// </summary>
        /// <param name="id">شناسه رویداد</param>
        /// <returns>نتیجه تحلیل هوشمند</returns>
        /// <response code="200">تحلیل موفق</response>
        /// <response code="404">رویداد پیدا نشد</response>
        [HttpPost("{id:guid}/analyze")]
        [ProducesResponseType(typeof(EventAnalysisResultDto), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 404)]
        public async Task<IActionResult> AnalyzeEvent(Guid id)
        {
            var result = await _sender.Send(new AnalyzeSystemEventCommand(id));
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        /// <summary>
        /// دریافت داشبورد وضعیت سیستم
        /// </summary>
        /// <returns>اطلاعات آماری سیستم</returns>
        [HttpGet("dashboard")]
        [ProducesResponseType(typeof(SystemDashboardDto), 200)]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _sender.Send(new GetSystemDashboardQuery());
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }
    }
}
