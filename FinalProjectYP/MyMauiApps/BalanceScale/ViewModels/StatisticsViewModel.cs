using BalanceScale.services;
using ViewModels;

namespace BalanceScale.ViewModels
{
    public class StatisticsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        public StatisticsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Statistics";
        }
    }
}
