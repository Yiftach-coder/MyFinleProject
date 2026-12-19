namespace BalanceScale.Views;

using ViewModels;
using services;

public partial class SettingsPage : ContentPage
{
    public SettingsPage() : this(new SettingsViewModel(new SQLiteDatabaseService()))
    {
    }
    public SettingsPage(SettingsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}