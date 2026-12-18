using BalanceScale.ViewModels;
using BalanceScale.services;
namespace BalanceScale.Views;

public partial class StatisticsPage : ContentPage
{
	public StatisticsPage() : this(new StatisticsViewModel(new SQLiteDatabaseService()))
    {
    }
    public StatisticsPage(StatisticsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}