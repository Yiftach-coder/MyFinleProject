using BalanceScale.services;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class HowToPlayViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public HowToPlayViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "How to Play";
        }
    }
}
