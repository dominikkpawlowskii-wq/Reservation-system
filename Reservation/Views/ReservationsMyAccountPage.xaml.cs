namespace Reservation.Views;

public partial class ReservationsMyAccountPage : ContentPage
{
	public ReservationsMyAccountPage(ReservationsMyAccoutViewModel reservationsMyAccoutViewModel)
	{
		InitializeComponent();
		BindingContext = reservationsMyAccoutViewModel;
	}



    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await((BindingContext) as ReservationsMyAccoutViewModel)?.AddReservationsToCollection()!;
    }
}