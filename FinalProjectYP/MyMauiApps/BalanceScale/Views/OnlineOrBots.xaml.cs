using BalanceScale.ViewModels;
using BalanceScale.services;
namespace BalanceScale.Views;
public partial class OnlineOrBots : ContentPage
{
	public OnlineOrBots() : this(new OnlineOrBotsViewModel(new SQLiteDatabaseService()))
    {
    }
    public OnlineOrBots(OnlineOrBotsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}