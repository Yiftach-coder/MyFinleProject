using BalanceScale.services;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public AboutViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "About";
        }
    }
}
