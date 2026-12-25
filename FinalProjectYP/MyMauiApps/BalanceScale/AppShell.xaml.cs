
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

            UpdateMenuVisibility();

            Navigated += (sender, args) => UpdateMenuVisibility();
            Navigating += OnShellNavigating;
        }

        private void UpdateMenuVisibility()
        {
            bool isGuest = AppSession.IsGuest;

            if (isGuest)
            {
                AccountMenuItem.Text = "Register / Log In";
                AccountMenuItem.IconImageSource = "login.png";
            }
            else
            {
                AccountMenuItem.Text = "Logout";
                AccountMenuItem.IconImageSource = "logout.png";
            }

            AdminFlyoutItem.IsVisible = AppSession.IsAdmin;
        }
        private async void OnShellNavigating(object sender, ShellNavigatingEventArgs e)
        {
            string target = e.Target.Location.OriginalString;

            bool isAdminPage = target.Contains("AdminPage");
            bool isRegisteredOnlyPage =
                target.Contains("UpdateUserDetail") ||
                target.Contains("Statistics") ||
                target.Contains("OnlineGameSetupPage");

            if (isAdminPage && !AppSession.IsAdmin)
            {
                e.Cancel();

                await DisplayAlertAsync(
                    "Access Denied",
                    "Only administrators can access this page.",
                    "OK");

                await GoToAsync("//MainPage");
                return;
            }

            if (isRegisteredOnlyPage && AppSession.IsGuest)
            {
                e.Cancel();

                await DisplayAlertAsync("Login Required","Please log in or create an account to access this feature.","OK");

                await GoToAsync("//MainPage");
            }
        }
        private async void OnAccountMenuItemClicked(object sender, EventArgs e)
        {
            FlyoutIsPresented = false;

            if (AppSession.IsGuest)
            {
                await GoToAsync("//WelcomePage");
                return;
            }

            AppSession.CurrentUser = null;

            UpdateMenuVisibility();

            await GoToAsync("//MainPage");
        }
        private async void OnGuestAuthMenuItemClicked(object sender, EventArgs e)
        {
            FlyoutIsPresented = false;
            await GoToAsync("//WelcomePage");
        }

        private async void OnLogoutMenuItemClicked(object sender, EventArgs e)
        {
            AppSession.CurrentUser = null;

            UpdateMenuVisibility();

            FlyoutIsPresented = false;
            await GoToAsync("//MainPage");
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            FlyoutIsPresented = false;
            await GoToAsync("SettingsPage");
        }
    }
}
