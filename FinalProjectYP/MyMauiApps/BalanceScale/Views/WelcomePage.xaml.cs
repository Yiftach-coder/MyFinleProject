
using ViewModels;

namespace BalanceScale.Views
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage() : this(new WelcomeViewModel())
        {
        }

        public WelcomePage(WelcomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("LoginPage");
        }

        private async void OnGuestClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
