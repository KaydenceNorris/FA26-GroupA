using AllianceMobileApp.ViewModel;

namespace AllianceMobileApp.Views;

public partial class Login : ContentPage
{
	public Login(LoginViewModel loginViewModel)
	{
		InitializeComponent();
		BindingContext = loginViewModel;
	}
}