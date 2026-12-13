using AllianceMobileApp.Model;
using AllianceMobileApp.Utility;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace AllianceMobileApp.ViewModel
{
    [QueryProperty(nameof(Item),"Item")]
    public partial class ItemDetailsViewModel : ObservableObject
    {
        private readonly IInventoryService _inventoryAPI;
        Item item;
        public Item Item
        {
            get => item;
            set
            {
                item = value;
                try
                {
                    string imageReturn = Convert.ToBase64String(item.Item_Image);
                    Img = $"data:image/webp;base64,{imageReturn}";
                }
                catch { Img = string.Empty; }
                OnPropertyChanged();
            }
        }
        string Img;
        //var base64String = Convert.ToBase64String(Model.Item.Item_Image);
        //        <img src = "data:image/webp;base64,@base64String"
        //             alt="@Model.Item.Item_Name" style="max-height:200px;" />

        public ItemDetailsViewModel(IInventoryService inventoryService)
        {
            _inventoryAPI = inventoryService;
        }
        [RelayCommand]
        private async Task GoToItemsListAsync(CancellationToken cancellationToken = default)
        {
            await Shell.Current.GoToAsync($"///MainPage");
        }
        [RelayCommand]
        private async Task CheckInAsync(CancellationToken ct = default)
        {
            string amount = await Shell.Current.DisplayPromptAsync("Add", "How many?");
            int Id = item.Item_ID;
            if (Int32.TryParse(amount, out int value))
            {
                await AddStockAsync(Id, value);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Check In Failed", "Please Enter a Number", "Close");
                return;
            }
        }
        [RelayCommand]
        private async Task CheckOutAsync(CancellationToken ct = default)
        {
            string amount = await Shell.Current.DisplayPromptAsync("Remove", "How many?");
            int Id = item.Item_ID;
            if (Int32.TryParse(amount, out int value))
            {
                await RemoveStockAsync(Id, value);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Check Out Failed", "Please Enter a Number", "Close");
                return;
            }
        }
        public async Task RemoveStockAsync(int Id, int amount)
        {
            if (Id < 0 || amount < 0)
            {
                if (amount == 0)
                {
                    Console.WriteLine("Passing through 0");
                    return;
                }
                //Error Message
                Console.WriteLine("Id and Amount Must be A Number");
                await Shell.Current.DisplayAlertAsync("Must be a Number!", "Id and Amount Must be A Number", "Close");
                return;
            }
            try
            {
                var result = await _inventoryAPI.RemoveSupplyStock(Id, amount);
                if (result != null && result.StatusCode == 200)
                {
                    await Shell.Current.DisplayAlertAsync("Check Out", $"{amount} {item.Item_Name} Successfully Removed!", "Close");
                    return;
                }
                else
                {
                    //Display Error Message
                    await Shell.Current.DisplayAlertAsync("User not returned!", "Uh oh! Seems the api hasn't returned your account, please try again later!", "Close");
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

        public async Task AddStockAsync(int Id, int amount)
        {
            if (Id < 0 || amount < 0)
            {
                if (amount == 0)
                {
                    Console.WriteLine("Passing through 0");
                    return;
                }
                //Error Message
                Console.WriteLine("Id and Amount Must be A Number");
                await Shell.Current.DisplayAlertAsync("Must be a Number!", "Id and Amount Must be A Number", "Close");
                return;
            }
            try
            {
                var result = await _inventoryAPI.AddSupplyStock(Id, amount);
                if (result != null && result.StatusCode == 200)
                {
                    await Shell.Current.DisplayAlertAsync("CheckIn", $"{amount} {item.Item_Name} Successfully Added!", "Close");
                    return;
                }
                else
                {
                    //Display Error Message
                    await Shell.Current.DisplayAlertAsync("User not returned!", "Uh oh! Seems the api hasn't returned your account, please try again later!", "Close");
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
