using Nonu_Stefania_Lab7.Models;
using Plugin.LocalNotification;
using Microsoft.Maui.Devices.Sensors; 
using Microsoft.Maui.ApplicationModel; 

namespace Nonu_Stefania_Lab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);
        //linia 22, 28 si 29 trebuie comentate cand se testeaza functionalitatea pe windows machine
        var options = new MapLaunchOptions
        {
            Name = "Magazinul meu preferat"
        };
        var shoplocation = locations?.FirstOrDefault();
        var myLocation = await Geolocation.GetLocationAsync();
        //var shoplocation = new Location(46.770341260747735, 23.62931366998593);
        //var myLocation = new Location(46.7733069648154, 23.62135644905441);
        /*linia 30 si 31 se comenteaza pentru testarea functionalitatii pe ambele platforme windows cat si pe android  
         prin hardcodarea coordonatelor*/
        var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);
        if (distance < 5)
        {
            var request = new NotificationRequest
            {
                Title = "Ai de facut cumparaturi in apropiere!",
                Description = address,
            };
            try
            {
                await LocalNotificationCenter.Current.Show(request);
            }
            catch (Exception)
            {
                await DisplayAlert("Notificare", "Ai de facut cumparaturi in apropiere!", "OK");
            }
            if (DeviceInfo.Platform == DevicePlatform.WinUI)
            {
                string lat = shoplocation.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string lon = shoplocation.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string url = $"https://www.google.com/maps/search/?api=1&query={lat},{lon}";

                await Launcher.OpenAsync(url);
            }
            else
            {
                await Map.OpenAsync(shoplocation, new MapLaunchOptions { Name = "Magazinul meu preferat" });
            }
        }
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        bool answer = await DisplayAlert("Confirmare", "Sigur dorești să ștergi acest magazin?", "Da", "Nu");

        if (answer)
        {
            await App.Database.DeleteShopAsync(shop);
            await Navigation.PopAsync();
        }
    }
}