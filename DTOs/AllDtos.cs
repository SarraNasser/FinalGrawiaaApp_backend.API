//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;

//namespace GrawiaaApp.API.DTOs
//{
//    // ==================== AUTH ====================
//    public class RegisterParentDto
//    {
//        [Required(ErrorMessage = "Email is required")]
//        [EmailAddress(ErrorMessage = "Invalid email format")]
//        public string Email { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Password is required")]
//        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
//        public string Password { get; set; } = string.Empty;

//        public string FullName { get; set; } = string.Empty;
//    }

//    public class RegisterChildDto
//    {
//        [Required(ErrorMessage = "Username is required")]
//        public string Username { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Password is required")]
//        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
//        public string Password { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Full name is required")]
//        public string FullName { get; set; } = string.Empty;

//        [Range(4, 15, ErrorMessage = "This app is for children aged 4 to 15 only")]
//        public int Age { get; set; }

//        public string? CharacterType { get; set; }
//        public string? CharacterName { get; set; }
//        public string? ParentEmail { get; set; }
//    }

//    public class LoginDto
//    {
//        [Required(ErrorMessage = "Enter username or email")]
//        public string UsernameOrEmail { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Enter password")]
//        public string Password { get; set; } = string.Empty;
//    }

//    public class AuthResponseDto
//    {
//        public string Token { get; set; } = string.Empty;
//        public string FullName { get; set; } = string.Empty;
//        public string Role { get; set; } = string.Empty;
//        public int UserId { get; set; }
//        public bool PasswordResetRequired { get; set; }
//    }

//    // ==================== DAILY LOGS ====================
//    public class AutoSaveLogDto
//    {
//        public string? MoodEmoji { get; set; }
//        public int WaterCups { get; set; }
//        public string? Note { get; set; }
//        public string? HomeworkStatus { get; set; }
//    }

//    public class CreateDailyLogDto
//    {
//        public string? MoodEmoji { get; set; }
//        public int WaterCups { get; set; }
//        public string? FoodNote { get; set; }
//        public string? ActivityNote { get; set; }
//        public string? LearningNote { get; set; }
//        public string? SleepNote { get; set; }
//    }

//    // ==================== GAMING SYSTEM ====================
//    public class AddTaskDto
//    {
//        public int ChildId { get; set; }
//        public string Title { get; set; } = string.Empty;
//        public string? Description { get; set; }
//        public int Points { get; set; }
//        public DateTime DueDate { get; set; }
//    }

//    public class AddRewardDto
//    {
//        public string Title { get; set; } = string.Empty;
//        public int Cost { get; set; }
//        public string? Description { get; set; }
//        public int ChildId { get; set; }
//    }

//    public class ClaimRewardDto
//    {
//        public int RewardId { get; set; }
//    }

//    // ==================== PARENT FEATURES ====================
//    public class ParentFeedbackDto
//    {
//        public int LogId { get; set; }
//        public string Content { get; set; } = string.Empty;
//    }

//    public class ConfirmLinkDto
//    {
//        public string Token { get; set; } = string.Empty;
//    }

//    // ==================== COMMUNICATION ====================
//    public class ChildMessageDto
//    {
//        public string Content { get; set; } = string.Empty;
//    }

//    public class DailyQuestionAnswerDto
//    {
//        public string Answer { get; set; } = string.Empty;
//    }

//    // ==================== PROFILE & STATS ====================
//    public class ChildProfileDto
//    {
//        public int Id { get; set; }
//        public string FullName { get; set; } = string.Empty;
//        public int TrustScore { get; set; }
//        public string? CharacterName { get; set; }
//        public string? CharacterType { get; set; }
//        public bool IsLinked { get; set; }
//        public List<BadgeDto> Badges { get; set; } = new();
//    }

//    public class BadgeDto
//    {
//        public string Name { get; set; } = string.Empty;
//        public string Description { get; set; } = string.Empty;
//        public string IconUrl { get; set; } = string.Empty;
//        public DateTime UnlockedAt { get; set; }
//    }

//    public class StatsResponseDto
//    {
//        public List<DailyLogSummaryDto> WeeklyLogs { get; set; } = new();
//        public CategoryDistribution PieChartData { get; set; } = new();
//    }

//    public class DailyLogSummaryDto
//    {
//        public string Date { get; set; } = string.Empty;
//        public int Water { get; set; }
//        public string Mood { get; set; } = string.Empty;
//    }

//    public class CategoryDistribution
//    {
//        public float StudyPercentage { get; set; }
//        public float SportsPercentage { get; set; }
//        public float FoodPercentage { get; set; }
//    }

//    // ==================== ANALYSIS (NLP Team) ⭐ ====================
//    public class AnalyzeTextDto
//    {
//        public string Emotion { get; set; } = string.Empty;    // "Joy", "Sadness"
//        public double Sentiment { get; set; }                  // 0.0 to 1.0
//        public bool IsHonest { get; set; }
//        public string? DetectedText { get; set; }
//    }

//    // ==================== ADMIN ====================
//    public class AddHobbyDto
//    {
//        public string Name { get; set; } = string.Empty;
//        public string? Icon { get; set; }
//        public string Category { get; set; } = string.Empty;   // "Sports", "Study"
//    }
//    public class RecommendationDto
//    {
//        public string Category { get; set; } = string.Empty;
//        public string Suggestion { get; set; } = string.Empty;
//    }
//}

//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;

//namespace GrawiaaApp.API.DTOs
//{
//    // ==================== AUTH ====================
//    public class RegisterParentDto
//    {
//        [Required(ErrorMessage = "Email is required")]
//        [EmailAddress(ErrorMessage = "Invalid email format")]
//        public string Email { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Password is required")]
//        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
//        public string Password { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Full name is required")]
//        [StringLength(100, MinimumLength = 3)]
//        public string FullName { get; set; } = string.Empty;
//    }

//    public class RegisterChildDto
//    {
//        [Required(ErrorMessage = "Username is required")]
//        [StringLength(20, MinimumLength = 3)]
//        public string Username { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Password is required")]
//        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
//        public string Password { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Full name is required")]
//        public string FullName { get; set; } = string.Empty;

//        [Range(4, 15, ErrorMessage = "This app is for children aged 4 to 15 only")]
//        public int Age { get; set; }

//        [Required(ErrorMessage = "Character type is required")]
//        public string? CharacterType { get; set; }

//        [StringLength(30)]
//        public string? CharacterName { get; set; }

//        [Required(ErrorMessage = "Parent email is required for linking")]
//        [EmailAddress]
//        public string? ParentEmail { get; set; }
//    }

//    public class LoginDto
//    {
//        [Required(ErrorMessage = "Enter username or email")]
//        public string UsernameOrEmail { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Enter password")]
//        public string Password { get; set; } = string.Empty;
//    }

//    public class AuthResponseDto
//    {
//        public string Token { get; set; } = string.Empty;
//        public string FullName { get; set; } = string.Empty;
//        public string Role { get; set; } = string.Empty;
//        public int UserId { get; set; }
//        public bool PasswordResetRequired { get; set; }
//    }

//    // ==================== DAILY LOGS ====================
//    public class AutoSaveLogDto
//    {
//        public string? MoodEmoji { get; set; }
//        [Range(0, 20)]
//        public int WaterCups { get; set; }
//        [StringLength(500)]
//        public string? Note { get; set; }
//        public string? HomeworkStatus { get; set; }
//    }

//    public class CreateDailyLogDto
//    {
//        [Required(ErrorMessage = "Mood selection is required")]
//        public string? MoodEmoji { get; set; }

//        [Range(0, 20, ErrorMessage = "Water cups must be between 0 and 20")]
//        public int WaterCups { get; set; }

//        [StringLength(500)]
//        public string? FoodNote { get; set; }

//        [StringLength(500)]
//        public string? ActivityNote { get; set; }

//        [Required(ErrorMessage = "Learning note is mandatory for AI analysis")]
//        [MinLength(10, ErrorMessage = "Please write at least 10 characters about your day")]
//        public string? LearningNote { get; set; }

//        [StringLength(500)]
//        public string? SleepNote { get; set; }
//    }

//    // ==================== GAMING SYSTEM ====================
//    public class AddTaskDto
//    {
//        [Required]
//        public int ChildId { get; set; }

//        [Required(ErrorMessage = "Task title is required")]
//        [StringLength(100)]
//        public string Title { get; set; } = string.Empty;

//        [StringLength(500)]
//        public string? Description { get; set; }

//        [Range(1, 1000, ErrorMessage = "Points must be between 1 and 1000")]
//        public int Points { get; set; }

//        [Required(ErrorMessage = "Due date is required")]
//        public DateTime DueDate { get; set; }
//    }

//    public class AddRewardDto
//    {
//        [Required(ErrorMessage = "Reward title is required")]
//        [StringLength(100)]
//        public string Title { get; set; } = string.Empty;

//        [Range(10, 10000, ErrorMessage = "Reward cost must be between 10 and 10000")]
//        public int Cost { get; set; }

//        [StringLength(500)]
//        public string? Description { get; set; }

//        [Required]
//        public int ChildId { get; set; }
//    }

//    public class ClaimRewardDto
//    {
//        [Required]
//        public int RewardId { get; set; }
//    }

//    // ==================== PARENT FEATURES ====================
//    public class ParentFeedbackDto
//    {
//        [Required]
//        public int LogId { get; set; }

//        [Required(ErrorMessage = "Feedback content cannot be empty")]
//        [StringLength(500, ErrorMessage = "Feedback is too long")]
//        public string Content { get; set; } = string.Empty;
//    }

//    public class ConfirmLinkDto
//    {
//        [Required]
//        public string Token { get; set; } = string.Empty;
//    }

//    // ==================== COMMUNICATION ====================
//    public class ChildMessageDto
//    {
//        [Required]
//        [StringLength(500)]
//        public string Content { get; set; } = string.Empty;
//    }

//    // تم إضافة هذا الـ DTO لتمكين الفرونت من عرض نص السؤال (صورة 3)
//    public class DailyQuestionDto
//    {
//        public int Id { get; set; }
//        public string QuestionText { get; set; } = string.Empty; // "What made you smile today?"
//    }

//    public class DailyQuestionAnswerDto
//    {
//        [Required]
//        [MinLength(5)]
//        public string Answer { get; set; } = string.Empty;
//        public int QuestionId { get; set; } // ربط الإجابة بالسؤال
//    }

//    // ==================== PROFILE & STATS ====================
//    public class ChildProfileDto
//    {
//        public int Id { get; set; }
//        public string FullName { get; set; } = string.Empty;
//        public int TrustScore { get; set; }
//        public int Level { get; set; } // ✨ تم الإضافة بناءً على (صورة 1 - Lv.5)
//        public int CurrentExp { get; set; } // لتمكين عرض شريط الخبرة
//        public string? CharacterName { get; set; }
//        public string? CharacterType { get; set; }
//        public bool IsLinked { get; set; }
//        public List<BadgeDto> Badges { get; set; } = new();
//    }

//    public class BadgeDto
//    {
//        public string Name { get; set; } = string.Empty;
//        public string Description { get; set; } = string.Empty;
//        public string IconUrl { get; set; } = string.Empty;
//        public DateTime? UnlockedAt { get; set; }
//        public bool IsUnlocked { get; set; } // ✨ تم الإضافة للتمييز بين الباجات المضيئة والمطفية (صورة 6)
//    }

//    public class StatsResponseDto
//    {
//        public List<DailyLogSummaryDto> WeeklyLogs { get; set; } = new();
//        public CategoryDistribution PieChartData { get; set; } = new();
//    }

//    public class DailyLogSummaryDto
//    {
//        public string Date { get; set; } = string.Empty; // "Mon", "Tue"...
//        public int Water { get; set; }
//        public string Mood { get; set; } = string.Empty;
//        public int ActivityScore { get; set; } // ✨ تم الإضافة لرسم الـ Bar Chart في (صورة 7)
//    }

//    public class CategoryDistribution
//    {
//        public float StudyPercentage { get; set; }
//        public float SportsPercentage { get; set; }
//        public float FoodPercentage { get; set; }
//    }

//    // ==================== ANALYSIS (NLP Team) ⭐ ====================
//    public class AnalyzeTextDto
//    {
//        [Required]
//        public string Emotion { get; set; } = string.Empty;

//        [Range(0.0, 1.0)]
//        public double Sentiment { get; set; }

//        [Required]
//        public bool IsHonest { get; set; }

//        public string? DetectedText { get; set; }
//    }

//    // ==================== ADMIN ====================
//    public class AddHobbyDto
//    {
//        [Required(ErrorMessage = "Hobby name is required")]
//        [StringLength(50)]
//        public string Name { get; set; } = string.Empty;

//        public string? Icon { get; set; }

//        [Required(ErrorMessage = "Category is required")]
//        public string Category { get; set; } = string.Empty;
//    }
//    public class RecommendationDto
//    {
//        public string Category { get; set; } = string.Empty;
//        public string Suggestion { get; set; } = string.Empty;
//    }
//}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GrawiaaApp.API.DTOs
{
    // ==================== 1. AUTHENTICATION (Login/Register) ====================
    public class RegisterParentDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;
    }

    public class RegisterChildDto
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(20, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;

        [Range(4, 15, ErrorMessage = "This app is for children aged 4 to 15 only")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Character type is required")]
        public string? CharacterType { get; set; }

        [StringLength(30)]
        public string? CharacterName { get; set; }

        [Required(ErrorMessage = "Parent email is required for linking")]
        [EmailAddress]
        public string? ParentEmail { get; set; }
    }

    public class LoginDto
    {
        [Required(ErrorMessage = "Enter username or email")]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter password")]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
        public bool PasswordResetRequired { get; set; }
    }

    // ==================== 2. DAILY LOGS (Images 2 & 4) ====================

    // يطابق صورة رقم 2: "Daily Journal - Quick Check-in"
    //public class AutoSaveLogDto
    //{
    //    public string? MoodEmoji { get; set; } // Sad, Meh, Good, Great, Amazing
    //    [Range(0, 20)]
    //    public int WaterCups { get; set; }     // "I drank 4 glasses"
    //    public string? Note { get; set; }           // "I feel great today"
    //    public string? HomeworkStatus { get; set; } // "I haven't done my homework yet"
    //}

    public class AutoSaveLogDto
    {
        public string MoodEmoji { get; set; }
        public string? FoodNote { get; set; }     // إضافة لدعم "What did you eat?"
        public string? ActivityNote { get; set; } // إضافة لدعم "Any physical activity?"
        public string? SleepNote { get; set; }    // إضافة لدعم "How did you sleep?"
        
    }
    
  
    public class CreateDailyLogDto
    {
        [Required]
        public string? MoodEmoji { get; set; }     // 1. How are you feeling?

        public string? FoodNote { get; set; }      // 2. What did you eat?

        public string? ActivityNote { get; set; }  // 3. Physical activity

        [Required]
        public string? LearningNote { get; set; }  // 4. What did you learn?

        public string? SleepNote { get; set; }     // 5. How did you sleep?

        public string? WaterIntake { get; set; }   // 6. Water intake (تم تغييرها لـ string)
    }

    // ==================== 3. PROFILE & JOURNEY (Images 1 & 6) ====================
    public class ChildProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int TrustScore { get; set; }
        public int Level { get; set; }         // (صورة 1 - Lv.5)
        public int CurrentExp { get; set; }    // شريط الـ Progress تحت المستوى
        public int MaxExp { get; set; } = 100; // القيمة العظمى للخبرة
        public string? CharacterName { get; set; }
        public string? CharacterType { get; set; }
        public bool IsLinked { get; set; }
        public List<BadgeDto> Badges { get; set; } = new();
    }

    public class BadgeDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public DateTime? UnlockedAt { get; set; }
        public bool IsUnlocked { get; set; } // لتمييز الباجات الملونة في صورة 6
    }

    // ==================== 4. STATISTICS & CHARTS (Image 7) ====================
    public class StatsResponseDto
    {
        public List<DailyLogSummaryDto> WeeklyLogs { get; set; } = new(); // للـ Bar Chart
        public CategoryDistribution PieChartData { get; set; } = new();   // للـ Pie Chart
    }

    public class DailyLogSummaryDto
    {
        public string Date { get; set; } = string.Empty; // "Mon", "Tue"
        public int Water { get; set; }
        public string Mood { get; set; } = string.Empty;
        public int ActivityScore { get; set; } // لرسم الارتفاع في الأعمدة
    }

    public class CategoryDistribution
    {
        public float StudyPercentage { get; set; }
        public float SportsPercentage { get; set; }
        public float FoodPercentage { get; set; }
    }

    // ==================== 5. DAILY QUESTION (Image 3) ====================
    public class DailyQuestionDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty; // "What made you smile today?"
    }

    public class DailyQuestionAnswerDto
    {
        [Required]
        [MinLength(5)]
        public string Answer { get; set; } = string.Empty;
        public int QuestionId { get; set; }
    }

    // ==================== 6. MESSAGING & NOTIFICATIONS (Image 5) ====================
    public class ChildMessageDto
    {
        [Required]
        [StringLength(500)]
        public string Content { get; set; } = string.Empty; // نص الرسالة للأب
    }

    // ==================== 7. PARENT & TASKS SYSTEM ====================
    public class ConfirmLinkDto
    {
        [Required]
        public string Token { get; set; } = string.Empty;
    }

   
    public class ParentFeedbackDto
    {
        [Required]
        public int LogId { get; set; }
        [Required]
        public string Content { get; set; } = string.Empty;
    }

    // ==================== 8. NLP & ANALYSIS ⭐ ====================
    public class AnalyzeTextDto
    {
        public string Emotion { get; set; } = string.Empty;
        public double Sentiment { get; set; }
        public bool IsHonest { get; set; }
        public string? DetectedText { get; set; }
    }
    public class RecommendationDto
    {
        public string Category { get; set; } = string.Empty;
        public string Suggestion { get; set; } = string.Empty;
    }
    public class ClaimRewardDto
    {
        [Required]
        public int RewardId { get; set; }
    }
    public class AddRewardDto
    {
        [Required(ErrorMessage = "Reward title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(10, 10000, ErrorMessage = "Reward cost must be between 10 and 10000")]
        public int Cost { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int ChildId { get; set; }
    }
    public class AddTaskDto
    {
        [Required]
        public int ChildId { get; set; }

        [Required(ErrorMessage = "Task title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 1000, ErrorMessage = "Points must be between 1 and 1000")]
        public int Points { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }
    }
}