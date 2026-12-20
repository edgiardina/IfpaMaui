using Ifpa.ViewModels;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace Ifpa.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CalendarDetailPage : ContentPage
    {
        CalendarDetailViewModel ViewModel;

        public CalendarDetailPage(CalendarDetailViewModel viewModel)
        {
            InitializeComponent();

            BindingContext = this.ViewModel = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            sheet.IsOpen = true;

            Shell.Current.Navigated -= OnShellNavigated;
            Shell.Current.Navigated += OnShellNavigated;

            try
            {               
                await ViewModel.ExecuteLoadItems();

                double latitudeOffset = .007;

                var mapLocation = new Location(ViewModel.Tournament.Latitude - latitudeOffset, ViewModel.Tournament.Longitude);

                MapSpan mapSpan = MapSpan.FromCenterAndRadius(mapLocation, Distance.FromKilometers(1));
                var calendarMap = new Microsoft.Maui.Controls.Maps.Map(mapSpan)
                {
                    IsZoomEnabled = false,
                    IsScrollEnabled = false,
                    MapType = MapType.Street,
                    IsTrafficEnabled = false
                };
                var pin = new Pin
                {
                    Label = ViewModel.Tournament.TournamentName,
                    Location = new Location(ViewModel.Tournament.Latitude, ViewModel.Tournament.Longitude),
                    Address = ViewModel.Tournament.RawAddress,
                    Type = PinType.Generic
                };

                pin.InfoWindowClicked += async (sender, e) => await ViewModel.OpenMap();
                pin.MarkerClicked += async (sender, e) => await ViewModel.OpenMap();

                calendarMap.Pins.Add(pin);

                mapShim.Children.Add(calendarMap);
                calendarMap.HeightRequest = DeviceDisplay.MainDisplayInfo.Height;
            }
            //unable to geocode position on the map, ignore. 
            catch (Exception)
            {
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            sheet.IsOpen = false;
            Shell.Current.Navigated -= OnShellNavigated;
        }

        // On Android, a link that jumps to another tab doesn't raise Disappearing here, and the sheet is its
        // own window, so it would stay on top of the new page. Reopen it when the user comes back to this tab.
        private void OnShellNavigated(object sender, ShellNavigatedEventArgs e)
        {
            sheet.IsOpen = Shell.Current.CurrentPage == this;
        }
    }
}