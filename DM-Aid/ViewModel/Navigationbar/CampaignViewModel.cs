using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DM_Aid.Model;
using DM_Aid.Services.Interfaces;
using System.Collections.ObjectModel;


namespace DM_Aid.ViewModel.Navigationbar
{
    public partial class CampaignViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        // In Shaa Allah, ObservableCollection is used to update the ui if a change happens
        // (gives notification when items get added or removed). 
        public ObservableCollection<Campaign> Campaigns { get; set; } = new ObservableCollection<Campaign>();

        // The next 4 newest campaigns
        public ObservableCollection<Campaign> LatestCampaigns { get; } = new();


        // True while the user pulls down to refresh (used by the RefreshView in HomePage.xaml)
        [ObservableProperty]
        public partial bool IsRefreshing { get; set; }


        public CampaignViewModel(
            IDataService dataService,
            IDialogService dialogService,
            INavigationService navigationService)
        {
            _dataService = dataService;
            _dialogService = dialogService;
            _navigationService = navigationService;
        }

        

        [RelayCommand]
        public async Task LoadCampaigns()
        {

            try
            {
                // Fetch everything first, so a failed load doesn't wipe what is already on screen
                var campaigns = (await _dataService.GetCampaign()).ToList();

                Campaigns.Clear();
                LatestCampaigns.Clear();

                foreach (var campaign in campaigns)
                {
                    Campaigns.Add(campaign);
                }




                foreach (var campaign in campaigns.Skip(1).Take(4))
                {
                    LatestCampaigns.Add(campaign);
                }
            }
            catch
            {
                await _dialogService.ShowAlert("Error", "Unable to load campaigns");
            }
        }

        // Pull-to-refresh
        [RelayCommand]
        private async Task Refresh()
        {
            try
            {
                await LoadCampaigns();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        // In Shaa Allah ta'ala, this func navigates to the pages
        public async Task NavToCampaignTabPage(Campaign campaign)
        {
            await _navigationService.GoToAsyncWithObject("CampaignTabPage",
                new Dictionary<string, object> { { "Campaign", campaign } });
        }

        public async Task NavToDonationPage(Campaign campaign)
        {
            await _navigationService.GoToAsyncWithObject("DonationPage",
                new Dictionary<string, object> { { "Campaign", campaign } });
        }

    }
}
