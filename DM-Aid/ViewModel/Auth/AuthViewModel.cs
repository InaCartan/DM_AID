using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DM_Aid.Services;
using DM_Aid.Services.Interfaces;


namespace DM_Aid.ViewModel.Auth
{
    public partial class AuthViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly INavigationService _navigationService;


        // Input Fields
        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string DonorName { get; set; } = string.Empty;


        // Field erros
        [ObservableProperty]
        public partial string EmailError { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string PasswordError { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string DonorNameError { get; set; } = string.Empty;


        public AuthViewModel(IAuthService authService, INavigationService navigationService)
        {
            _authService = authService;
            _navigationService = navigationService;
        }

        [RelayCommand]
        private async Task LogIn()
        {

            ClearErrors();

            if (!ValidateLogin())
                return;

            try
            {
                await _authService.LogIn(Email, Password);
                //await _navigationService.GoToAsync("//HomePage");
                await _navigationService.GoToAsync(AppRoutes.Home);

            }
            catch
            {
                PasswordError = "Forkeret email eller adgangskode, venligst prøv igen";

                // TODO: show not only PasswordError -> show specific error (network error, wrong login and so on...)

            }
        }


        [RelayCommand]
        private async Task SignUp()
        {

            ClearErrors();

            if (!ValidateSignUp())
                return;

            try
            {
                await _authService.SignUp(Email, Password, DonorName);

                //await _navigationService.GoToAsync("//HomePage");
                await _navigationService.GoToAsync(AppRoutes.Home);

            }
            catch
            {
                EmailError = "Whoops! Noget gik galt, prøv igen";

                // TODO: show not only EmailError-> show specific error (network error, wrong login and so on...)

            }
        }

        private void ClearErrors()
        {
            EmailError = string.Empty;
            PasswordError = string.Empty;
            DonorNameError = string.Empty;
        }


        //-- REDIRECTS --

        [RelayCommand]
        private async Task SignUpRedirect()
        {
            //await _navigationService.GoToAsync("//SignUpPage");
            await _navigationService.GoToAsync(AppRoutes.Signup);


        }

        [RelayCommand]
        private async Task LogInRedirect()
        {
            //await _navigationService.GoToAsync("//LoginPage");
            await _navigationService.GoToAsync(AppRoutes.Login);

        }


        // -- VALIDATIONS --

        private bool ValidateLogin()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(Email))
            {
                EmailError = "Email er nødvendigt";
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                PasswordError = "Adgangskode er nødvendigt";
                ok = false;
            }

            return ok;
        }

        private bool ValidateSignUp()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(Email))
            {
                EmailError = "Email er nødvendigt";
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(DonorName))
            {
                DonorNameError = "Navn er nødvendigt";
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                PasswordError = "Adgangskode er nødvendigt";
                ok = false;
            }

            return ok;
        }

        

    }
}
