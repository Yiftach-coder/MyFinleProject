using ViewModels;
using BalanceScale.services;

namespace BalanceScale.ViewModels
{
    public class BotGameSetupViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public BotGameSetupViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Bot Game Setup";
        }
    }
}
