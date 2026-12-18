using Models;
using BalanceScale.services;
using ViewModels;
namespace BalanceScale.ViewModels
{
    public class OnlineGameSetupViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public OnlineGameSetupViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Online Game Setup";
        }
    }
}
