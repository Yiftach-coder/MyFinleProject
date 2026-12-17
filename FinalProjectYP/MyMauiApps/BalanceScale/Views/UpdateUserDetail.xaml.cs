using BalanceScale.services;
using BalanceScale.ViewModels;

namespace BalanceScale.Views;

public partial class UpdateUserDetail : ContentPage
{
    public UpdateUserDetail(): this(new UpdateUserDetailViewModel(new SQLiteDatabaseService()))
    {
    }

    public UpdateUserDetail(UpdateUserDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}