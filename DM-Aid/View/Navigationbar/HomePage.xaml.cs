using DM_Aid.Model;
using DM_Aid.Services.Interfaces;
using DM_Aid.ViewModel.Navigationbar;

namespace DM_Aid.View.Navigationbar;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;
    private readonly IAuthService _authService;

    public HomePage(HomeViewModel viewModel, IAuthService authService)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _authService = authService;
        BindingContext = viewModel;
    }

    // In Shaa Allah, this func is called when this page appears, and loads campaigns
    // - thus refreshing the page.
    // LoadCampaignsByRegion handles its own errors, so this async void can't crash the app.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCampaignsByRegion();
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