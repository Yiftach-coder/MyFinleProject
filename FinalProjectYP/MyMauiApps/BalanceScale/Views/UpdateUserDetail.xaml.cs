using BalanceScale.ViewModels;

namespace BalanceScale.Views;

public partial class UpdateUserDetail : ContentPage
{
	public UpdateUserDetail(UpdateUserDetailViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}