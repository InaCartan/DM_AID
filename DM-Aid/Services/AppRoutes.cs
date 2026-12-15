using DM_Aid.View.Auth;
using DM_Aid.View.Navigationbar;
using DM_Aid.View.Donation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DM_Aid.Services
{
    public static class AppRoutes
    {
        // This is registered separately in AppShell.xaml.cs
        public const string Donation = nameof(DonationPage);
        public const string CampaignTab = nameof(CampaignTabPage);


        // These are defined directly inside AppShell.xaml in a ShellContent.
        public const string Home = "//" + nameof(HomePage);
        public const string Campaign = "//" + nameof(CampaignPage);
        public const string Profile = "//" + nameof(ProfilePage);

        public const string Login = "//" + nameof(LoginPage);
        public const string Signup = "//" + nameof(SignupPage);

    }
}
