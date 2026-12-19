using BalanceScale.Views;
using Models;
using Microsoft.Extensions.DependencyInjection;
namespace BalanceScale
{
    public partial class AppShell : Shell
    {
        public AppShell(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            Routing.RegisterRoute("LoginPage", typeof(LoginPage));
            Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("UpdateUserDetail", typeof(UpdateUserDetail));
            Routing.RegisterRoute("AdminPage", typeof(AdminPage));
            Routing.RegisterRoute("About", typeof(About));
            Routing.RegisterRoute("HowToPlayPage", typeof(HowToPlayPage));
            Routing.RegisterRoute("Statistics", typeof(StatisticsPage));
            Routing.RegisterRoute("OnlineOrBots", typeof(OnlineOrBots));
            Routing.RegisterRoute("OnlineGameSetupPage", typeof(OnlineGameSetupPage));
            Routing.RegisterRoute("BotGameSetupPage", typeof(BotGameSetupPage));
            Routing.RegisterRoute("SettingsPage", typeof(SettingsPage));

            var mainPage = serviceProvider.GetRequiredService<MainPage>();

            var mainShellContent = Items
                .OfType<FlyoutItem>()
                .First(item => item.Route == "MainPage")
                .Items
                .First()
                .Items
                .First();

            mainShellContent.Content = mainPage;

            UpdateAdminVisibility();

            Navigated += (sender, args) => UpdateAdminVisibility();
        }

        private void UpdateAdminVisibility()
        {
            AdminFlyoutItem.IsVisible = AppSession.IsAdmin;
        }

        private async void OnLogoutMenuItemClicked(object sender, EventArgs e)
        {
            // 1. איפוס המשתמש המחובר בסשן הגלובלי
            AppSession.CurrentUser = null;

            // 2. סגירת התפריט וניווט חזרה למסך השער
            Shell.Current.FlyoutIsPresented = false;
            await Shell.Current.GoToAsync("//WelcomePage");
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            Shell.Current.FlyoutIsPresented = false;
            await Shell.Current.GoToAsync("SettingsPage");
        }
    }
}
