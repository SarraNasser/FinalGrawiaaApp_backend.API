
using GrawiaaApp.API.Data;
using GrawiaaApp.API.Interfaces;

namespace GrawiaaApp.API.Logic
{
    public class GamingService : IGamingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEnumerable<IScoreObserver> _observers;

        public GamingService(ApplicationDbContext context, IEnumerable<IScoreObserver> observers)
        {
            _context = context;
            _observers = observers;
        }

        public async Task<double> UpdateScore(int userId, int points)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return 0;

            // 1. حماية السكور (Clamp) بين 0 و 100 حسب الـ SRS
            double oldScore = user.TrustScore;
            user.TrustScore = Math.Clamp(user.TrustScore + points, 0, 100);

            // 2. تسجيل تاريخ التغيير (مهم جداً للرسوم البيانية للأب)
            _context.TrustScoreHistories.Add(new TrustScoreHistory
            {
                ChildId = userId,
                ScoreAtTimestamp = user.TrustScore,
                RecordedAt = DateTime.UtcNow,
                Reason = points > 0 ? "إنجاز مهمة/صدق" : "سلوك سلبي/عدم صدق"
            });

            await _context.SaveChangesAsync();

            // 3. إبلاغ المراقبين (الأوسمة والإشعارات)
            foreach (var observer in _observers)
            {
                await observer.Execute(userId, user.TrustScore);
            }

            return user.TrustScore;
        }
    }
}