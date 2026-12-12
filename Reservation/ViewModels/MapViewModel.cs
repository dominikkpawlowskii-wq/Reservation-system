using Mapsui;
using Mapsui.Limiting;
using Mapsui.Tiling;
using Mapsui.UI.Maui;

namespace Reservation.ViewModels
{
    public partial class MapViewModel : BaseViewModel, IRecipient<RestaurantsMessage>
    {
        public IGeocoding Geocoding { get; set; }

        public ObservableCollection<RestaurantInfo>? Restaurants { get; set; }

        public readonly Dictionary<string, Location> LocationsCache = [];
        public readonly Dictionary<string, Placemark> PlacemarksCache = [];
        [ObservableProperty]
        public partial RestaurantInfo RestaurantInfo { get; set; }
        [ObservableProperty]
        public partial MapView? MapView { get; set; }
        [ObservableProperty]
        public partial bool IsVisible { get; set; }
        public MapViewModel(IGeocoding geocoding)
        {
            Restaurants = [];
            Geocoding = geocoding;
            RestaurantInfo = new();

            ConfigureMap();
        }

        private void MapView_MapClicked(object? sender, MapClickedEventArgs e)
        {
            IsActive = false;
        }

        private async void MapView_PinClicked(object? sender, PinClickedEventArgs e)
        {
            //e.Handled = true;

            /*Location location = LocationsCache.FirstOrDefault(l => l.Value.Latitude == e.Pin.Position.Latitude && l.Value.Longitude == e.Pin.Position.Longitude).Value;

            if (location != null)
            {
                string locationKey = $"{location.Latitude},{location.Longitude}";

                if (!PlacemarksCache.ContainsKey(locationKey))
                {

                    var placemarks = await Geocoding.GetPlacemarksAsync(location.Latitude, location.Longitude);

                    Placemark placemark = placemarks.FirstOrDefault()!;
                    PlacemarksCache.Add(locationKey, placemark);


                    AssignRestaurantAndadresToVariables(placemark);
                }
                else
                {
                    string lKey = $"{location.Latitude},{location.Longitude}";
                    var placemark = PlacemarksCache.SingleOrDefault(placemark => placemark.Key == lKey).Value;
                    AssignRestaurantAndadresToVariables(placemark);
                }



            }*/




        }

        

        public async Task AddPinOnMap()
        {
            if (MapView.Pins.Count != 0)
            {
                MapView.Pins.Clear();
            }

            foreach (var restaurant in Restaurants!)
            {
                string adresRestaurant = $"{restaurant.RestaurantAddressInfo?.Street} {restaurant.RestaurantAddressInfo!.ApartmentNumber} {restaurant.RestaurantAddressInfo?.City}";
                var locations = await Geocoding.GetLocationsAsync(adresRestaurant);
                var location = locations.SingleOrDefault();

                if (location != null)
                {
                    MapView.Pins.Add(new Pin
                    {
                        Label = restaurant?.Name,
                        Position = new Position(location.Latitude, location.Longitude)

                    });
                }
            }
        }
        [RelayCommand]
        private async Task GoToRestaurantDetailPage()
        {
            await Shell.Current.GoToAsync(nameof(RestaurantDetailPage), true, new Dictionary<string, object>
            {
                {nameof(RestaurantInfo), RestaurantInfo }
            });
        }

        public void ConfigureMap()
        {
            MapView = new MapView();
            MapView.Map.Navigator.Limiter = new ViewportLimiterKeepWithinExtent();
            MapView.Map.Layers.Add(OpenStreetMap.CreateTileLayer($"myAgent"));
            MapView.Map.Layers.Remove(MapView.MyLocationLayer);
            MapView.RotationLock = true;
            MapView.IsNorthingButtonVisible = false;
            MapView.IsMyLocationButtonVisible = false;

            MapView.MapClicked += MapView_MapClicked;
            MapView.PinClicked += MapView_PinClicked;
        }

        public void Receive(RestaurantsMessage message)
        {
            foreach (var r in message.Value)
                Restaurants!.Add(r);
        }
    }
}
