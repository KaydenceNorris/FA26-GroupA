using AllianceMobileApp.ViewModel;

namespace AllianceMobileApp.Views;

public partial class CheckIn : ContentPage
{
	public CheckIn(CheckInViewModel checkInViewModel)
	{
		InitializeComponent();
		BindingContext = checkInViewModel;
	}
}