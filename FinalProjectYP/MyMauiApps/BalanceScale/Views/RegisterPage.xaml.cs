using BalanceScale.services;
using ViewModels;

namespace BalanceScale.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage() : this(new RegisterViewModel(new SQLiteDatabaseService()))
    {
    }
    public RegisterPage(RegisterViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }
}