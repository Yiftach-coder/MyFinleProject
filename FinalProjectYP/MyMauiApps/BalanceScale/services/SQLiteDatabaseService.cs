using SQLite;
using Models;

namespace BalanceScale.services
{
    public class SQLiteDatabaseService : IDatabaseService
    {
        Task InitializeAsync();
        private SQLiteAsyncConnection? _connection;
        private readonly string _databasePath;
        private readonly SQLiteOpenFlags _flags;
       
        public SQLiteDatabaseService() : this(Constants.DatabasePath, Constants.Flags)
        {
        }
        public SeedInitialDataAsync()
        {
            // בדיקה אם יש משתמשים קיימים במסד הנתונים
            var existingUsers = await _connection!.Table<User>().ToListAsync();
            if (existingUsers.Count == 0)
            {
                // אם אין משתמשים, ניצור משתמש ברירת מחדל
                var defaultUser = new User
                {
                    Username = "admin",
                    Email = "admin@gmail.com",
                    Password = "admin123"

                };
                await _connection!.InsertAsync(defaultUser);
            }
            
        }

        public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags = Constants.Flags)
        {
            _databasePath = databasePath;
            _flags = flags;
        }

        public async Task<User> GetUserAsync(string username)
        {
            await InitializeAsync();
            return await _connection!.Table<User>()
                                  .Where(u => u.Username.ToLower() == username.ToLower())
                                  .FirstOrDefaultAsync();
        }

        public async Task<User> ValidateUserAsync(string username, string password)
        {
            await InitializeAsync();

            // מסד הנתונים מחפש שורה שבה גם השם וגם הסיסמה תואמים במדויק
            return await _connection!.Table<User>()
                                     .Where(u => u.Username.ToLower() == username.ToLower()
                                              && u.Password == password)
                                     .FirstOrDefaultAsync();
        }
        // בדיקה האם שם המשתמש כבר קיים במערכת (למניעת כפילויות)
        public async Task<bool> DoesUserExistAsync(string username)
        {
            await InitializeAsync();

            // סופר כמה משתמשים קיימים עם השם הזה (0 או 1)
            var count = await _connection!.Table<User>()
                                          .Where(u => u.Username.ToLower() == username.ToLower())
                                          .CountAsync();

            // אם נמצאה שורה אחת או יותר, מחזיר true (המשתמש קיים)
            return count > 0;
        }

        public async Task<bool> RegisterUserAsync(User user)
        {
            await InitializeAsync();

            // שימוש במתודה הבוליאנית החדשה לקריאות מקסימלית
            bool exists = await DoesUserExistAsync(user.Username);
            if (exists)
            {
                return false; // שם המשתמש תפוס, הרישום נכשל
            }

            // אם השם פנוי - נשמור את המשתמש החדש
            var result = await _connection!.InsertAsync(user);
            return result > 0;
        }
    }
}
