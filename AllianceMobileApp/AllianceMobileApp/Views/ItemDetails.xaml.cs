using AllianceMobileApp.ViewModel;

namespace AllianceMobileApp.Views;

public partial class ItemDetails : ContentPage
{
	public ItemDetails(ItemDetailsViewModel itemDetailsViewModel)
	{
		InitializeComponent();
		BindingContext = itemDetailsViewModel;
	}
}