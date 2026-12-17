using BalanceScale.services;
using BalanceScale.ViewModels;

namespace BalanceScale.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage() : this(new MainViewModel(new SQLiteDatabaseService()))
        {
        }
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        


    }
}