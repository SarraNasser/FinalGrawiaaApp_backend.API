using GrawiaaApp.API.Models;
using System.Collections.Generic;
using System;

namespace GrawiaaApp.API.Models
{
    public class DailyLogEntry
    {
        public int Id { get; set; }
        public int ChildId { get; set; }
        public virtual ApplicationUser Child { get; set; } = null!;
        public DateTime LogDate { get; set; } = DateTime.UtcNow;

        // --- البيانات الرقمية والأساسية ---
        public int WaterCups { get; set; }
        public string? MoodEmoji { get; set; }
        public string? FoodFruitsVeggies { get; set; }
        public string? ReligiousPractice { get; set; }
        public string? ChoresStatus { get; set; }
        public string? HomeworkStatus { get; set; }
        public string? Sports { get; set; }
        public string? HobbiesToday { get; set; }
        public string? SocialInteraction { get; set; }
        public int SleepHours { get; set; }

        // --- حقول الملاحظات التفصيلية (تمت إضافتها لحل أخطاء الكنترولر) ---
        public string? FoodNote { get; set; }       // ملاحظات الطعام
        public string? ActivityNote { get; set; }   // ملاحظات الأنشطة والرياضة
        public string? LearningNote { get; set; }   // ملاحظات المذاكرة والتعلم
        public string? SleepNote { get; set; }      // ملاحظات النوم

        // --- حقول الـ NLP والتحليل الذكي ---
        public string? DetectedEmotion { get; set; } // Joy, Sad, Anger...
        public double? SentimentScore { get; set; }  // من 0.0 إلى 1.0
        public bool IsHonest { get; set; } = true;

        // --- حقل التحكم ---
        public bool IsFinalized { get; set; } = false; // هل تم إغلاق اليوم؟

        // --- التشفير والخصوصية ---
        public string? Note { get; set; } // النص المشفر العام

        // --- العلاقات ---
        public virtual ICollection<ParentFeedback> Feedbacks { get; set; } = new List<ParentFeedback>();
    }
}