
using BalanceScale.services;
using Models;
using ViewModels;
using System.Windows.Input;

namespace BalanceScale.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IDatabaseService? _databaseService;

        public bool IsAdmin => AppSession.IsAdmin;

        public ICommand UpdateUserDetailCommand { get; }
        public ICommand AdminCommand { get; }
        public ICommand HowToPlayCommand { get; }
        public ICommand PlayCommand { get; }
        public ICommand StatisticsCommand { get; }

        public MainViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "BalanceScale";

            UpdateUserDetailCommand = new Command(async () =>
                await Shell.Current.GoToAsync("UpdateUserDetail"));

            AdminCommand = new Command(async () =>
                await Shell.Current.GoToAsync("AdminPage"));

            HowToPlayCommand = new Command(async () =>
                await Shell.Current.GoToAsync("HowToPlayPage"));

            PlayCommand = new Command(async () =>
                await Shell.Current.GoToAsync("OnlineOrBots"));

            StatisticsCommand = new Command(async () =>
                await Shell.Current.GoToAsync("Statistics"));
        }
    }
}
