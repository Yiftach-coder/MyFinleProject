namespace BalanceScale.Views;
using ViewModels;
using services;
public partial class HowToPlayPage : ContentPage
{
	public HowToPlayPage() : this(new HowToPlayViewModel(new SQLiteDatabaseService()))
    {
    }
    public HowToPlayPage(HowToPlayViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}