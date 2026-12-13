using AllianceMobileApp.Model;
using AllianceMobileApp.Utility;
using System.Runtime.CompilerServices;
using ZXing.Net.Maui;

namespace AllianceMobileApp.Views;

public partial class BarcodeScanIn : ContentPage
{
    private readonly IInventoryService _inventoryAPI;

    private GetItemResponseModel response;
    private Item item;
    public Item Item
    {
        get => item;
        set
        {
            if(item != value)
            {
                item = value;
                OnPropertyChanged("Item");
                
            }
        }
    }

    public BarcodeScanIn(IInventoryService inventoryService)
    {
        InitializeComponent();
        barcodeView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormat.Codabar,
            AutoRotate = true,
            Multiple = false,
            DelayBetweenAnalyzingFrames = 300,
            DelayBetweenContinuousScans = 1000,
            CameraResolutionSelector = SelectCameraResolution
        };
        _inventoryAPI = inventoryService;
    }

    static CameraResolution SelectCameraResolution(IReadOnlyList<CameraResolution> resolutions)
    {
        if (resolutions.Count == 0)
        {
            return new CameraResolution(640, 480);
        }
        return resolutions
            .OrderBy(resolution => Math.Abs((resolution.Width * resolution.Height) - (1280 * 720)))
            .ThenBy(resolution => Math.Abs(resolution.Width - 1280) + Math.Abs(resolution.Height - 720))
            .First();
    }
    protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        barcodeView.IsDetecting = true;
    }

    protected override void OnDisappearing()
    {
        barcodeView.IsDetecting = false;
        barcodeView.IsTorchOn = false;
        base.OnDisappearing();
    }

    private async void BackToList(object sender, EventArgs args)
    {
        await MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync($"///MainPage"));
    }

    private async void BarcodeDetected(object sender, BarcodeDetectionEventArgs e)
    {
        int serial;
        foreach (var barcode in e.Results)
        {

            var first = e.Results?.FirstOrDefault();
            if (first != null)
            {
                try
                {
                    serial = Convert.ToInt32(first.Value);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return;
                }
                    response = await _inventoryAPI.GetItem(serial);
                if (response != null)
                {
                    item = response.Item;
                    Dictionary<string, object> query = new()
                    {
                        {nameof(Item), item}
                    };
                    await MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync($"///ItemDetails", query));
                }
            }
        }
    }
}

