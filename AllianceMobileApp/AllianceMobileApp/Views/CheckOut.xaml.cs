using AllianceMobileApp.ViewModel;

namespace AllianceMobileApp.Views;

public partial class CheckOut : ContentPage
{
	public CheckOut(CheckOutViewModel checkOutViewModel)
	{
		InitializeComponent();
		BindingContext = checkOutViewModel;
	}
}