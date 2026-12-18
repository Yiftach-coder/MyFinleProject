using ViewModels;
using BalanceScale.services;
using Models;

namespace BalanceScale.ViewModels
{
    public class OnlineOrBotsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public OnlineOrBotsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Online or Bots";
        }
    }
}
