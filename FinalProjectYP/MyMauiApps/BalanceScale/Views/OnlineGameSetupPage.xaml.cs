namespace BalanceScale.Views;
using ViewModels;
using services;
public partial class OnlineGameSetupPage : ContentPage
{
	public OnlineGameSetupPage() : this(new OnlineGameSetupViewModel(new SQLiteDatabaseService()))
    {
    }
    public OnlineGameSetupPage(OnlineGameSetupViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
		
	}
}