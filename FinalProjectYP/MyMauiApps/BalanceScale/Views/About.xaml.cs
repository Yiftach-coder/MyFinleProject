using BalanceScale.ViewModels;
namespace BalanceScale.Views;

public partial class About : ContentPage
{
	public About(AboutViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}