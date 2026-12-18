using BalanceScale.services;
using Models;
using System.Windows.Input;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private string _username = string.Empty;
        private string _password = string.Empty;
        
        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }
        

        public LoginViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            // הגדרת מאפיין הכותרת הקיים ב-BaseViewModel
            Title = "Login";

            LoginCommand = new Command(async () => await OnLoginAsync(), CanLogin);
            NavigateToRegisterCommand = new Command(async () => await OnNavigateToRegisterAsync());
            
        }

        private bool CanLogin()
        {
            // הכפתור יהיה אפור/מנוטרל כל עוד אחד מהשדות ריק
            return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
        }


        private async Task OnLoginAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            ((Command)LoginCommand).ChangeCanExecute();

            // קריאה למתודה המאובטחת החדשה
            var user = await _databaseService.ValidateUserAsync(Username.Trim(), Password);

            IsLoading = false;
            ((Command)LoginCommand).ChangeCanExecute();

            // אם הוחזר משתמש - סימן שהשם והסיסמה נכונים!
            if (user != null)
            {
                AppSession.CurrentUser = user;

                await ShowAlertAsync("Welcome back", $"Hello, {user.Username}!", "OK");
                //await Shell.Current.GoToAsync("MainPage");
                // ה- // קריטי כדי להחליף את מצב המסך הראשי ולפתוח את תפריט הצד
                await Shell.Current.GoToAsync("MainPage");
            }
            else
            {
                // אם הוחזר null - או שהשם לא קיים או שהסיסמה שגויה
                await ShowAlertAsync("Error", "Invalid username or password", "OK");
            }
        }


        private async Task OnNavigateToRegisterAsync()
        {
            await Shell.Current.GoToAsync("RegisterPage");
        }
        
    }
}