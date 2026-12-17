using BalanceScale.services;
using BalanceScale.ViewModels;

namespace BalanceScale.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage()
    {
        InitializeComponent();

        BindingContext = new AdminViewModel(new SQLiteDatabaseService());
    }
}