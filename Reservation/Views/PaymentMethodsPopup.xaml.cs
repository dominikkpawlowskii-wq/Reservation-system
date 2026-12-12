namespace Reservation.Views;

public partial class PaymentMethodsPopup : Popup
{
	public PaymentMethodsPopup(PaymentMethodViewModel paymentMethodViewModel)
	{
		InitializeComponent();
		BindingContext = paymentMethodViewModel;
	}
}