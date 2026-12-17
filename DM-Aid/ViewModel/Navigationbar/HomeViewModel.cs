using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DM_Aid.Model;
using DM_Aid.Services;
using DM_Aid.Services.Interfaces;
using System.Collections.ObjectModel;


namespace DM_Aid.ViewModel.Navigationbar
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        // In Shaa Allah, ObservableCollection is used to update the ui if a change happens
        // (gives notification when items get added or removed). 
        public ObservableCollection<Campaign> MiddleEastCampaigns { get; } = new();
        public ObservableCollection<Campaign> AfricaCampaigns { get; } = new();
        public ObservableCollection<Campaign> EuropeCampaigns { get; } = new();

        // The next 4 newest campaigns
        public ObservableCollection<Campaign> LatestCampaigns { get; } = new();


        // True while the user pulls down to refresh (used by the RefreshView in HomePage.xaml)
        [ObservableProperty]
        public partial bool IsRefreshing { get; set; }


        public HomeViewModel(
            IDataService dataService, 
            IDialogService dialogService, 
            INavigationService navigationService)
        {
            _dataService = dataService;
            _dialogService = dialogService;
            _navigationService = navigationService;
        }

        [RelayCommand]
        public async Task LoadCampaignsByRegion()
        {
            try
            {
                var campaigns = (await _dataService.GetCampaign()).ToList();

                MiddleEastCampaigns.Clear();
                AfricaCampaigns.Clear();
                EuropeCampaigns.Clear();
                LatestCampaigns.Clear();

                foreach (var campaign in campaigns)
                {
                    switch (campaign.Region)
                    {
                        case "Mellem Østen":
                            MiddleEastCampaigns.Add(campaign);
                            break;
                        case "Afrika":
                            AfricaCampaigns.Add(campaign);
                            break;
                        case "Europa":
                            EuropeCampaigns.Add(campaign);
                            break;
                    }
                }

                
                foreach (var campaign in campaigns.Take(4))
                {
                    LatestCampaigns.Add(campaign);
                }
            }
            catch
            {
                await _dialogService.ShowAlert("Error", "Unable to load campaigns, try to refresh page");
            }
        }

        // Pull-to-refresh
        [RelayCommand]
        private async Task Refresh()
        {
            try
            {
                await LoadCampaignsByRegion();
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
