using GrawiaaApp.API.Data;
using GrawiaaApp.API.DTOs;
using GrawiaaApp.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GrawiaaApp.API.Controllers
{
    [Authorize(Roles = "Child")]
    [Route("api/[controller]")]
    [ApiController]
    public class ChildrenController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ChildrenController(ApplicationDbContext context)
        {
            _context = context;
        }

        #region Profile & Badges (Images 1 & 6)
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var child = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new ChildProfileDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    TrustScore = u.TrustScore,
                    Level = u.Level,
                    CurrentExp = u.CurrentExp,
                    MaxExp = 100, // ثابت لعرض البروجرس بار في صورة 1
                    CharacterName = u.CharacterName,
                    CharacterType = u.CharacterType,
                    IsLinked = u.ParentId != null,
                    Badges = _context.Badges
                        .Where(b => b.ChildId == userId)
                        .Select(b => new BadgeDto
                        {
                            Name = b.Name,
                            Description = b.Description,
                            IconUrl = b.IconUrl,
                            UnlockedAt = b.UnlockedAt,
                            IsUnlocked = b.UnlockedAt != null
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (child == null) return NotFound(new { message = "Child profile not found." });
            return Ok(child);
        }
        #endregion

        #region Daily Journaling (Images 2 & 4)
        [HttpPatch("quick-check-in")]
        public async Task<IActionResult> QuickCheckIn([FromBody] AutoSaveLogDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var today = DateTime.UtcNow.Date;

            var log = await _context.DailyLogEntries
                .FirstOrDefaultAsync(l => l.ChildId == userId && l.LogDate.Date == today);

            if (log == null)
            {
                log = new DailyLogEntry { ChildId = userId, LogDate = DateTime.UtcNow };
                _context.DailyLogEntries.Add(log);
            }

            if (!string.IsNullOrEmpty(dto.MoodEmoji)) log.MoodEmoji = dto.MoodEmoji;
            if (!string.IsNullOrEmpty(dto.FoodNote)) log.FoodNote = dto.FoodNote;
            if (!string.IsNullOrEmpty(dto.ActivityNote)) log.ActivityNote = dto.ActivityNote;
            if (!string.IsNullOrEmpty(dto.SleepNote)) log.SleepNote = dto.SleepNote;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Quick Check-in saved! 🍃" });
        }

        [HttpPost("save-my-day")]
        public async Task<IActionResult> SaveMyDay([FromBody] CreateDailyLogDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var today = DateTime.UtcNow.Date;

            var log = await _context.DailyLogEntries
                .FirstOrDefaultAsync(l => l.ChildId == userId && l.LogDate.Date == today);

            if (log == null)
            {
                log = new DailyLogEntry { ChildId = userId, LogDate = DateTime.UtcNow };
                _context.DailyLogEntries.Add(log);
            }

            log.MoodEmoji = dto.MoodEmoji;
            log.FoodNote = dto.FoodNote;
            log.ActivityNote = dto.ActivityNote;
            log.LearningNote = dto.LearningNote;
            log.SleepNote = dto.SleepNote;

            // ذكاء برمجى: تحويل النص (I drank 5 glasses) لرقم للموديل القديم
            if (!string.IsNullOrEmpty(dto.WaterIntake))
            {
                var digits = new string(dto.WaterIntake.Where(char.IsDigit).ToArray());
                log.WaterCups = int.TryParse(digits, out int cups) ? cups : 0;
            }

            log.IsFinalized = true;

            // نظام المكافآت (SRS 1.4)
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.CurrentExp += 20;
                if (user.CurrentExp >= 100)
                {
                    user.Level += 1;
                    user.CurrentExp = 0;
                }
                user.TrustScore += 2;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Save My Day! Your journal is locked in the treasure chest 🏴‍☠️✨" });
        }
        #endregion

        #region Statistics (Image 7)
        [HttpGet("my-statistics")]
        public async Task<IActionResult> GetStats()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var logs = await _context.DailyLogEntries
                .Where(l => l.ChildId == userId)
                .OrderByDescending(l => l.LogDate)
                .Take(7)
                .ToListAsync();

            if (!logs.Any()) return Ok(new { message = "No stats available yet." });

            var total = (float)logs.Count;
            var stats = new StatsResponseDto
            {
                WeeklyLogs = logs.Select(l => new DailyLogSummaryDto
                {
                    Date = l.LogDate.ToString("ddd"),
                    Water = l.WaterCups,
                    Mood = l.MoodEmoji ?? "Good",
                    ActivityScore = (l.WaterCups * 10) + (string.IsNullOrEmpty(l.ActivityNote) ? 0 : 30)
                }).ToList(),
                PieChartData = new CategoryDistribution
                {
                    StudyPercentage = (logs.Count(l => !string.IsNullOrEmpty(l.LearningNote)) / total) * 100,
                    SportsPercentage = (logs.Count(l => !string.IsNullOrEmpty(l.ActivityNote)) / total) * 100,
                    FoodPercentage = (logs.Count(l => !string.IsNullOrEmpty(l.FoodNote)) / total) * 100
                }
            };

            return Ok(stats);
        }
        #endregion

        #region Daily Question & Communication (Images 3 & 5)
        [HttpGet("daily-question")]
        public async Task<IActionResult> GetDailyQuestion()
        {
            var questions = new List<DailyQuestionDto>
            {
                new DailyQuestionDto { Id = 1, QuestionText = "What made you smile today?" },
                new DailyQuestionDto { Id = 2, QuestionText = "What was the best thing you ate today?" }
            };
            return Ok(questions[new Random().Next(questions.Count)]);
        }


        [HttpPost("submit-question-answer")]
        public async Task<IActionResult> SubmitAnswer([FromBody] DailyQuestionAnswerDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var today = DateTime.UtcNow.Date;

            // بنجيب اليومية بتاعة النهاردة عشان نخزن فيها الإجابة
            var log = await _context.DailyLogEntries
                .FirstOrDefaultAsync(l => l.ChildId == userId && l.LogDate.Date == today);

            if (log == null)
            {
                log = new DailyLogEntry { ChildId = userId, LogDate = DateTime.UtcNow };
                _context.DailyLogEntries.Add(log);
            }

            log.Note = $"Daily Question Answer: {dto.Answer}";

            
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.CurrentExp += 5;
                if (user.CurrentExp >= 100)
                {
                    user.Level += 1;
                    user.CurrentExp = 0;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Great answer! Your plant grew a little more! 🌱✨" });
        }


        [HttpPost("send-message-to-parent")]
        public async Task<IActionResult> SendMessageToParent([FromBody] ChildMessageDto dto)
        {
            var childId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var child = await _context.Users.FindAsync(childId);

            if (child?.ParentId == null) return BadRequest("No linked parent.");

            var notification = new Notification
            {
                Message = $"From {child.FullName}: {dto.Content}",
                ReceiverId = (int)child.ParentId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Message sent to parent! 💌" });
        }
        #endregion
    

          #region Parent Linking
          [HttpPost("confirm-parent-link")]
        public async Task<IActionResult> ConfirmParentLink([FromBody] ConfirmLinkDto dto)
        {
            var childId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var child = await _context.Users.FindAsync(childId);

            var linkRequest = await _context.ParentLinkRequests
                .FirstOrDefaultAsync(r => r.ChildId == childId && r.Token == dto.Token && !r.IsUsed);

            if (linkRequest == null || linkRequest.ExpiryDate < DateTime.UtcNow)
                return BadRequest("Invalid or expired token.");

            var parent = await _context.Users.FirstOrDefaultAsync(u => u.Email == linkRequest.ParentEmail);
            if (parent == null) return BadRequest("Parent not found.");

            child.ParentId = parent.Id;
            linkRequest.IsUsed = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Parent linked successfully! 🎉" });
        }
        #endregion
    }
}