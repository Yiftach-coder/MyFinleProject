namespace BalanceScale.Views;
using services;
using ViewModels;
public partial class BotGameSetupPage : ContentPage
{
	public BotGameSetupPage() : this(new BotGameSetupViewModel(new SQLiteDatabaseService()))
	{
	}
	public BotGameSetupPage(BotGameSetupViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}