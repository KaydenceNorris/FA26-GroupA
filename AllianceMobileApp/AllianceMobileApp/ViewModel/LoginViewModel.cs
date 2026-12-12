using AllianceMobileApp.Model;
using AllianceMobileApp.Utility;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AllianceMobileApp.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IInventoryService _inventoryAPI;

        [ObservableProperty]
        private string? email;
        [ObservableProperty]
        private string? password;

        public LoginViewModel(IInventoryService inventoryService)
        {
            _inventoryAPI= inventoryService;

        }

        [RelayCommand]
        public async Task LoginAsync()
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) {
                //Error Message
                Console.WriteLine("Username & Password Must not be Null");
                await Shell.Current.DisplayAlertAsync("Username & Password Can't be Null", "Please Fill in a Username and Password!", "Close");
                return;
            }
            try
            {
                
                UserModel model = new UserModel { User_id = 0, User_Email = email, User_Password = password, User_Role = "" };
                var result = await _inventoryAPI.Login(model);
                if (result != null && result.StatusCode == 200)
                {
                    await Shell.Current.GoToAsync("//MainPage");
                }
                else
                {
                    //Error Messages Handled in Inventory Service
                    return;
                }
            }
            catch (Exception ex)
            {
                //Display Error
                Console.WriteLine(ex.Message);
                await Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "Close");
                return;
            }
        }
    }
}
