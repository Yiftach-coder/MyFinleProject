using BalanceScale.services;
using ViewModels;
using System.Windows.Input;

namespace BalanceScale.ViewModels
{
    public class OnlineOrBotsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ICommand BotGameCommand { get; }
        public ICommand OnlineGameCommand { get; }

        public OnlineOrBotsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Choose Game Mode";

            BotGameCommand = new Command(async () =>
                await Shell.Current.GoToAsync("BotGameSetupPage"));

            OnlineGameCommand = new Command(async () =>
                await Shell.Current.GoToAsync("OnlineGameSetupPage"));
        }
    }
}
