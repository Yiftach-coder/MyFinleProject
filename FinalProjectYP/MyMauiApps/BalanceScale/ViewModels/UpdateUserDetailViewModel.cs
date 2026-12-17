using BalanceScale.services;
using Models;
using System.Windows.Input;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class UpdateUserDetailViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _username = string.Empty;
        private string _email = string.Empty;
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    ((Command)SaveCommand).ChangeCanExecute();
                }
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                if (_confirmPassword != value)
                {
                    _confirmPassword = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPasswordMatch));
                    ((Command)SaveCommand).ChangeCanExecute();
                }
            }
        }

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)SaveCommand).ChangeCanExecute();
                }
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    ((Command)SaveCommand).ChangeCanExecute();
                }
            }
        }

        public bool IsPasswordMatch => !string.IsNullOrEmpty(Password) && Password == ConfirmPassword;

        public UpdateUserDetailViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "Update User Details";

            SaveCommand = new Command(
                async () => await SaveAsync(),
                () => CanSave());

            CancelCommand = new Command(async () =>
                await Shell.Current.GoToAsync(".."));

            if (AppSession.CurrentUser != null)
            {
                Username = AppSession.CurrentUser.Username;
                Email = AppSession.CurrentUser.Email;
                Password = AppSession.CurrentUser.Password;
                
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   Password == ConfirmPassword;
        }

        private async Task SaveAsync()
        {
            if (IsLoading)
                return;

            var currentUser = AppSession.CurrentUser;

            if (currentUser == null)
            {
                await ShowAlertAsync(
                    "Error",
                    "No user is currently logged in.",
                    "OK");

                await Shell.Current.GoToAsync("//WelcomePage");
                return;
            }

            if (!System.Net.Mail.MailAddress.TryCreate(
                    Email.Trim(), out _))
            {
                await ShowAlertAsync(
                    "Invalid Email",
                    "Please enter a valid email address.",
                    "OK");

                return;
            }

            IsLoading = true;

            try
            {
                var updatedUser = new User
                {
                    Id = currentUser.Id,
                    Username = Username.Trim(),
                    Email = Email.Trim(),
                    Password = Password.Trim(),
                    Role = currentUser.Role
                };

                bool success =
                    await _databaseService.UpdateUserAsync(updatedUser);

                if (success)
                {
                    AppSession.CurrentUser = updatedUser;

                    await ShowAlertAsync(
                        "Success",
                        "Your details have been updated successfully!",
                        "OK");

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await ShowAlertAsync(
                        "Error",
                        "This username is already taken.",
                        "OK");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}