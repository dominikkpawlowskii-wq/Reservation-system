namespace Reservation.Interfaces
{
    public interface IReservationHttpClient
    {
        public CancellationTokenSource CancellationTokenSource { get; set; }
        public Task<TokensDTO> Login(AuthenticationDTO authenticationDTO);
        public Task<bool> Register(CreateAccountDTO createAccountDTO);
        public Task<IEnumerable<RestaurantDetailsDTO>> GetAllRestaurants();
        public Task<RestaurantTableDTO> GetRestaurantTable(int id);
        public Task<RestaurantTableDTO> GetRestaurantTable(int numberPlace, int id);
        public Task<AccountDTO> GetAccount(string access);
        public Task<ApiResponse<Order>> CreateOrder(ReservationDTO reservationDTO);
        public Task<ApiResponse<Order>> CaptureOrder(string orderId);
        public Task<HttpResponseMessage> CreateReservation(ReservationDTO reservationDTO);
        public Task<HttpResponseMessage> UpdateAccountPoints(AccountDTO accountDTO);
        public Task<HttpResponseMessage> UpdateReservation(ReservationDTO reservationDTO);
        public Task<IEnumerable<ReservationForAccountDTO>> GetAccountReservations(int id);
        public Task<bool> DeleteReservation(ReservationDTO reservationDTO);
    }
}
