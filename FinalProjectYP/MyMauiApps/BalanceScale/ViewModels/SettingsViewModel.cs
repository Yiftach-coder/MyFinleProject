using BalanceScale.services;
using System.Windows.Input;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public ICommand UpdateUserDetailCommand { get; }
        public SettingsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Settings";

            UpdateUserDetailCommand = new Command(async () =>
                await Shell.Current.GoToAsync("UpdateUserDetail"));
        }
    }
}
