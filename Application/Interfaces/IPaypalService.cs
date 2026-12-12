namespace Application.Interfaces
{
    public interface IPaypalService
    {
        public void ConfigurePaypalApi(string ClientId, string SecretKey);
        public Task<ApiResponse<Order>> CreateOrderByPaypal(ReservationDTO reservationDTO);
        public Task<ApiResponse<Order>> CapturePayment(string orderId);
    }
}
