using DM_Aid.ViewModel.Auth;

namespace DM_Aid.View.Auth;

public partial class SignupPage : ContentPage
{
	public SignupPage(AuthViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}

