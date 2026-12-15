using BalanceScale.services;
using ViewModels;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BalanceScale.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IDatabaseService? _databaseService;
    }
}
