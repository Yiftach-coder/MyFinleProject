using BalanceScale.services;
using Models;
using ViewModels;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BalanceScale.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IDatabaseService? _databaseService;
        public ICommand UpdateUserDetailCommand { get; }
        public bool IsAdmin => AppSession.IsAdmin;
        public ICommand AdminCommand { get; }


        public MainViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Name_Of_Project";

            UpdateUserDetailCommand = new Command(async () =>await Shell.Current.GoToAsync("UpdateUserDetail"));
            AdminCommand = new Command(async () => await Shell.Current.GoToAsync("AdminPage"));

        }

        
    }
}
