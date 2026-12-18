using DM_Aid.ViewModel.Donation;

namespace DM_Aid.View.Donation;

public partial class CampaignTabPage : ContentPage
{
    public CampaignTabPage(CampaignTabViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}