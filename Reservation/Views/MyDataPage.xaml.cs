namespace Reservation.Views;

public partial class MyDataPage : ContentPage
{
	public MyDataPage(MyDataViewModel myDataViewModel)
	{
		InitializeComponent();
		BindingContext = myDataViewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
    }

	
}