using BalanceScale.services;
using Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<User> Users { get; } = new();

        public ICommand UpdateRoleCommand { get; }
        public ICommand DeleteUserCommand { get; }

        public AdminViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "Admin Panel";

            UpdateRoleCommand = new Command<User>(
                async user => await UpdateRoleAsync(user));

            DeleteUserCommand = new Command<User>(
                async user => await DeleteUserAsync(user));

            _ = LoadUsersAsync();
        }

        public async Task LoadUsersAsync()
        {
            if (!AppSession.IsAdmin)
            {
                await ShowAlertAsync(
                    "Access Denied",
                    "Only administrators can access this page.",
                    "OK");

                await Shell.Current.GoToAsync("//WelcomePage");
                return;
            }

            IsLoading = true;

            try
            {
                var users = await _databaseService.GetAllUsersAsync();

                Users.Clear();

                foreach (var user in users)
                {
                    Users.Add(user);
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task UpdateRoleAsync(User user)
        {
            if (!AppSession.IsAdmin || user == null)
                return;

            if (AppSession.CurrentUser?.Id == user.Id)
            {
                await ShowAlertAsync(
                    "Not Allowed",
                    "You cannot change your own role.",
                    "OK");

                await LoadUsersAsync();
                return;
            }

            bool success = await _databaseService.UpdateUserRoleAsync(
                user.Id,
                user.Role);

            if (success)
            {
                await ShowAlertAsync(
                    "Success",
                    $"Role updated for {user.Username}.",
                    "OK");
            }
            else
            {
                await ShowAlertAsync(
                    "Error",
                    "The role could not be updated. Make sure at least one administrator remains.",
                    "OK");

                await LoadUsersAsync();
            }
        }

        private async Task DeleteUserAsync(User user)
        {
            if (!AppSession.IsAdmin || user == null)
                return;

            if (AppSession.CurrentUser?.Id == user.Id)
            {
                await ShowAlertAsync(
                    "Not Allowed",
                    "You cannot delete your own account.",
                    "OK");

                return;
            }

            bool confirm = await ShowConfirmAsync(
                "Delete User",
                $"Are you sure you want to delete {user.Username}?",
                "Delete",
                "Cancel");

            if (!confirm)
                return;

            bool success = await _databaseService.DeleteUserAsync(user.Id);

            if (success)
            {
                Users.Remove(user);

                await ShowAlertAsync(
                    "Success",
                    "User deleted successfully.",
                    "OK");
            }
            else
            {
                await ShowAlertAsync(
                    "Error",
                    "The user could not be deleted. Make sure at least one administrator remains.",
                    "OK");
            }
        }
    }
}