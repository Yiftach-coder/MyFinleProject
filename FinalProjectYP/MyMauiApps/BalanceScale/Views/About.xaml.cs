using BalanceScale.services;
using BalanceScale.ViewModels;
namespace BalanceScale.Views;

public partial class About : ContentPage
{
    public About() : this(new AboutViewModel(new SQLiteDatabaseService()))
    {
    }
    public About(AboutViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}