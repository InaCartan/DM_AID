
using DM_Aid.Model;
using DM_Aid.ViewModel.Navigationbar;

namespace DM_Aid.View.Navigationbar;

public partial class CampaignPage : ContentPage
{

    CampaignViewModel _viewModel;

	public CampaignPage(CampaignViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // In Shaa Allah, this function is called when this page appears, and loads campaigns
    // - thus refreshing the page.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCampaigns();
    }

    private async void OnReadMoreClicked(object sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Campaign campaign })
            await _viewModel.NavToCampaignTabPage(campaign);
    }

    private async void OnDonateClicked(object sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Campaign campaign })
            await _viewModel.NavToDonationPage(campaign);
    }
}