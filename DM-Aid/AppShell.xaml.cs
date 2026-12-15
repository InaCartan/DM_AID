using DM_Aid.Services;
using DM_Aid.Services.Interfaces;
using DM_Aid.View.Navigationbar;
using DM_Aid.View.Donation;

namespace DM_Aid
{
    public partial class AppShell : Shell
    {

        private readonly IAuthService _authService;

        public AppShell(IAuthService authService)
        {
            InitializeComponent();

            _authService = authService;

            Routing.RegisterRoute(AppRoutes.CampaignTab, typeof(CampaignTabPage));
            Routing.RegisterRoute(AppRoutes.Donation, typeof(DonationPage));
        }


        public async Task InitializeAsync()
        {

            if (_authService.CurrentUser() == null)
            {
                FlyoutBehavior = FlyoutBehavior.Disabled;
                await GoToAsync(AppRoutes.Login);
            }
            else
            {
                FlyoutBehavior = FlyoutBehavior.Flyout;
                await GoToAsync(AppRoutes.Home);
            }

        }
    }
}
