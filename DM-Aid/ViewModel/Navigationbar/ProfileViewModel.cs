using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DM_Aid.Services.Interfaces;
using System.Globalization; 

namespace DM_Aid.ViewModel.Navigationbar
{
    public partial class ProfileViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private readonly IDataService _dataService;

        private readonly INavigationService _navigationService;

        [ObservableProperty]
        public partial string DonorName { get; set; } = string.Empty;


        [ObservableProperty]
        public partial string DonorInitial { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string JoinedDate { get; set; } = string.Empty;

    public ProfileViewModel(
            IDialogService dialogService,
            IAuthService authService,
            IDataService dataService,
            INavigationService navigationService)
        {
            _authService = authService;
            _dialogService = dialogService;
            _dataService = dataService;
            _navigationService = navigationService;
        }


        [RelayCommand]
        public async Task LoadProfile()
        {
            // BismiIllah
            // Load the current user and save their info
            // If there is no info about the user, then navigate to new ProfilePage that shows the
            // user that he can register
            

            var user = _authService.CurrentUser();
            if (user != null)
            {
                if (string.IsNullOrWhiteSpace(user.Id))
                {
                    DonorName = string.Empty;
                    return;
                }

                var donor = await _dataService.GetDonor(user.Id);
                DonorName = donor?.donorName ?? string.Empty;
                DonorInitial = DonorName.Length > 0 ? DonorName[0].ToString().ToUpper() : "?";
                JoinedDate = donor != null
                    ? donor.MadeAt.ToString("d. MMMM yyyy", new CultureInfo("da-DK"))
                    : string.Empty;
            }
            else
            {
                await _dialogService.ShowAlert(
                   "Whoops...",
                   "It's seems that you're not registered. It's free!"
                   );

                return;
            }
        }
    }
}
