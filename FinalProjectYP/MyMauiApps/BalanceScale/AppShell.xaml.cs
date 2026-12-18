using BalanceScale.Views;
using Models;
namespace BalanceScale
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("LoginPage", typeof(LoginPage));
            Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("UpdateUserDetail",typeof(UpdateUserDetail));
            Routing.RegisterRoute("AdminPage", typeof(AdminPage));
            Routing.RegisterRoute("About", typeof(About));
            Routing.RegisterRoute("HowToPlayPage", typeof(HowToPlayPage));
            Routing.RegisterRoute("Statistics", typeof(StatisticsPage));
            Routing.RegisterRoute("OnlineOrBots", typeof(OnlineOrBots));
        }

        private async void OnLogoutMenuItemClicked(object sender, EventArgs e)
        {
            // 1. איפוס המשתמש המחובר בסשן הגלובלי
            AppSession.CurrentUser = null;

            // 2. סגירת התפריט וניווט חזרה למסך השער
            Shell.Current.FlyoutIsPresented = false;
            await Shell.Current.GoToAsync("//WelcomePage");
        }
    }
}
