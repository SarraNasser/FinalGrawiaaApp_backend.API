using GrawiaaApp.API.Data;
using GrawiaaApp.API.DTOs;
using GrawiaaApp.API.Interfaces;
using GrawiaaApp.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GrawiaaApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalysisController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IGamingService _gamingService; // إضافة المحرك الأساسي

        public AnalysisController(ApplicationDbContext context, IGamingService gamingService)
        {
            _context = context;
            _gamingService = gamingService;
        }

        /// <summary>
        /// تحليل الـ Daily Log بالـ NLP وتحديث السكور (SRS 1.5)
        /// </summary>
        [HttpPost("analyze-log/{logId}")]
        public async Task<IActionResult> AnalyzeLog(int logId, [FromBody] AnalyzeTextDto dto)
        {
            // 1. استخدام Include لجلب بيانات الطفل مع السجل لمنع الـ Null Error
            var log = await _context.DailyLogEntries
                .Include(l => l.Child)
                .FirstOrDefaultAsync(l => l.Id == logId);

            if (log == null) return NotFound("Log not found");

            // 2. حفظ نتائج التحليل القادمة من فريق الـ NLP
            log.DetectedEmotion = dto.Emotion;
            log.SentimentScore = dto.Sentiment;
            log.IsHonest = dto.IsHonest;

            // 3. تحديث الـ Trust Score باستخدام الـ GamingService لضمان تشغيل الأوسمة والإشعارات
            // الصدق يعطي +2 والكذب يخصم -5
            int scoreImpact = dto.IsHonest ? 2 : -5;
            await _gamingService.UpdateScore(log.ChildId, scoreImpact);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Analysis saved and Trust Score updated!",
                impact = scoreImpact > 0 ? $"+{scoreImpact}" : $"{scoreImpact}"
            });
        }

        /// <summary>
        /// الحصول على توصيات ذكية بناءً على تحليل الأداء (SRS 1.7)
        /// </summary>
        [HttpGet("recommendations/{childId}")]
        [Authorize]
        public async Task<IActionResult> GetRecommendations(int childId)
        {
            var recentLogs = await _context.DailyLogEntries
                .Where(l => l.ChildId == childId && l.LogDate >= DateTime.UtcNow.AddDays(-7))
                .ToListAsync();

            if (!recentLogs.Any()) return Ok(new { recommendations = new List<string> { "Start logging your day to get smart tips! 🚀" } });

            var recommendations = new List<RecommendationDto>();

            // منطق التوصيات (Smart AI Logic)
            if (recentLogs.Count(l => string.IsNullOrEmpty(l.ActivityNote)) > 3)
                recommendations.Add(new RecommendationDto { Category = "Sports", Suggestion = "Try playing football with friends 3x/week! ⚽" });

            if (recentLogs.Count(l => l.LearningNote?.Length < 5) > 3)
                recommendations.Add(new RecommendationDto { Category = "Study", Suggestion = "Read 15 mins daily before bed 📚" });

            if (recentLogs.Average(l => l.SentimentScore) < 0.5)
                recommendations.Add(new RecommendationDto { Category = "Emotional", Suggestion = "Write 3 things you're grateful for! 😊" });

            return Ok(new { recommendations });
        }

        /// <summary>
        /// تقرير أسبوعي شامل للوالد (SRS 3.2)
        /// </summary>
        [Authorize(Roles = "Parent")]
        [HttpGet("weekly-report/{childId}")]
        public async Task<IActionResult> GetWeeklyReport(int childId)
        {
            // جلب الـ ID الخاص بالأب من الـ Token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            var parentId = int.Parse(userIdClaim);

            // التأكد أن الطفل يخص هذا الأب
            var child = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == childId && u.ParentId == parentId);

            if (child == null) return Forbid("You are not authorized to view this child's report.");

            var weekLogs = await _context.DailyLogEntries
                .Where(l => l.ChildId == childId && l.LogDate >= DateTime.UtcNow.AddDays(-7))
                .ToListAsync();

            // حساب التوصيات داخلياً لعرضها في التقرير
            var recommendationsResult = await GetRecommendations(childId) as OkObjectResult;
            var recommendationsData = recommendationsResult?.Value;

            return Ok(new
            {
                childName = child.FullName,
                currentTrustScore = child.TrustScore,
                stats = new
                {
                    totalLogsThisWeek = weekLogs.Count,
                    honestyRate = weekLogs.Count > 0 ? (double)weekLogs.Count(l => l.IsHonest) / weekLogs.Count * 100 : 0,
                    averageMoodScore = weekLogs.Any() ? weekLogs.Average(l => l.SentimentScore) : 0.5,
                    redFlags = weekLogs.Count(l => l.SentimentScore < 0.3)
                },
                smartRecommendations = recommendationsData
            });
        }
    }
}