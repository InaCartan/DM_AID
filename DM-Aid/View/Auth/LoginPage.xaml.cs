using DM_Aid.ViewModel.Auth;

namespace DM_Aid.View.Auth;

public partial class LoginPage : ContentPage
{
	public LoginPage(AuthViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}