using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DM_Aid.Model;
using DM_Aid.Services.Interfaces;

namespace DM_Aid.ViewModel.Donation
{
    // Shell puts the tapped campaign (sent under the key "Campaign") into the Campaign property
    [QueryProperty(nameof(Campaign), "Campaign")]
    public partial class CampaignTabViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        public partial Campaign? Campaign { get; set; }

        public CampaignTabViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        [RelayCommand]
        private async Task NavToDonationPage()
        {
            if (Campaign == null)
                return;

            await _navigationService.GoToAsyncWithObject("DonationPage",
                new Dictionary<string, object> { { "Campaign", Campaign } });
        }
    }
}