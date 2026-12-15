using BalanceScale.services;
using BalanceScale.ViewModels;

namespace BalanceScale.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() : this(new LoginViewModel(new SQLiteDatabaseService()))
    {
    }
    public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}