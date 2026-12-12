namespace Reservation.Views;

public partial class SearchPage : ContentPage
{
	public SearchPage(SearchViewModel searchViewModel)
	{
		InitializeComponent();
		BindingContext = searchViewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

		await ((SearchViewModel)BindingContext).LoadRestaurants();
    }
}