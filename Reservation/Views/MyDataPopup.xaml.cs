namespace Reservation.Views;

public partial class MyDataPopup : Popup
{
	public MyDataPopup(PopupViewModel popupViewModel)
	{
		InitializeComponent();
        BindingContext = popupViewModel;
	}
}