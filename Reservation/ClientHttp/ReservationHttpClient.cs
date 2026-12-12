namespace Reservation.ClientHttp
{
    public class ReservationHttpClient : IReservationHttpClient
    {
        public HttpClient HttpClient { get; set; }
        public ReservationHttpClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
                {
                    if (cert != null && cert.Issuer.Equals("CN=localhost"))
                        return true;
                    return errors == System.Net.Security.SslPolicyErrors.None;
                }
            };
            HttpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://10.0.2.2:7004/api/")
            };
        }
        public CancellationTokenSource CancellationTokenSource { get; set; } = new CancellationTokenSource(5000);

        public async Task<TokensDTO> Login(AuthenticationDTO authenticationDTO)
        {
            var response = await HttpClient!.PostAsJsonAsync("authentication/login", authenticationDTO, CancellationTokenSource.Token);

            if (response!.IsSuccessStatusCode)
            {
                TokensDTO? tokens = await response.Content.ReadFromJsonAsync<TokensDTO>();

                return tokens!;
            }

            throw new HttpRequestException("Request failed!");
        }

        public async Task<bool> Register(CreateAccountDTO createAccountDTO)
        {
            var response = await HttpClient!.PostAsJsonAsync("account", createAccountDTO);

            if (response.IsSuccessStatusCode)
            {
                return response.IsSuccessStatusCode;
            }
            else
            {
                return !response.IsSuccessStatusCode;
            }
        }
        public async Task<HttpResponseMessage> CreateReservation(ReservationDTO reservationDTO)
        {
            var response = await HttpClient!.PostAsJsonAsync("reservation", reservationDTO);


            return response.EnsureSuccessStatusCode();
        }

        public async Task<IEnumerable<RestaurantDetailsDTO>> GetAllRestaurants()
        {
            var response = await HttpClient!.GetAsync("restaurant");

            if (response.IsSuccessStatusCode)
            {
                var Restaurants = await response.Content.ReadFromJsonAsync<IEnumerable<RestaurantDetailsDTO>>();

                return Restaurants!;
            }

            return [];
        }

        public async Task<HttpResponseMessage> UpdateAccountPoints(AccountDTO accountDTO)
        {
            var response = await HttpClient!.PutAsJsonAsync("account", accountDTO);

            return response.EnsureSuccessStatusCode();
        }

        public async Task<ApiResponse<Order>> CreateOrder(ReservationDTO reservationDTO)
        {
            var response = await HttpClient!.PostAsJsonAsync("paypal/order", reservationDTO);

            if (response.IsSuccessStatusCode)
            {
                ApiResponse<Order> result = await response.Content.ReadFromJsonAsync<ApiResponse<Order>>();

                return result!;
            }

            throw new HttpRequestException("Order request failed!");
        }
        public async Task<ApiResponse<Order>> CaptureOrder(string orderId)
        {
            var response = await HttpClient!.PostAsJsonAsync("paypal/capture", orderId);

            if (response.IsSuccessStatusCode)
            {
                ApiResponse<Order> result = await response.Content.ReadFromJsonAsync<ApiResponse<Order>>() ?? throw new Exception("Failed capture the order!");

                return result!;
            }
            throw new HttpRequestException("Capture order request failed!");

        }

        public async Task<RestaurantTableDTO> GetRestaurantTable(int id)
        {
            var response = await HttpClient!.GetAsync("restaurantTable");

            if (response.IsSuccessStatusCode)
            {
                RestaurantTableDTO restaurantTableDTO = await response.Content.ReadFromJsonAsync<RestaurantTableDTO>() ?? throw new("Failed get restaurantTable!");

                return restaurantTableDTO!;
            }
            throw new HttpRequestException("Request failed!");
        }

        public async Task<RestaurantTableDTO> GetRestaurantTable(int numberPlace, int id)
        {
            var response = await HttpClient.GetAsync($"restaurantTable/single?{nameof(numberPlace)}={numberPlace}&{nameof(id)}={id}");

            if (response.IsSuccessStatusCode)
            {
                RestaurantTableDTO restaurantTableDTO = await response.Content.ReadFromJsonAsync<RestaurantTableDTO>() ?? throw new("Failed get restaurantTable!");

                return restaurantTableDTO;
            }
            throw new HttpRequestException("Request failed!");
        }

        public async Task<IEnumerable<ReservationForAccountDTO>> GetAccountReservations(int id)
        {
            var response = await HttpClient.GetAsync($"reservation/{id}");

            if (response.IsSuccessStatusCode)
            {
                IEnumerable<ReservationForAccountDTO> reservationForAccountDTO = await response.Content.ReadFromJsonAsync<IEnumerable<ReservationForAccountDTO>>() ?? throw new Exception("Failed get reservations for account!");

                return reservationForAccountDTO;
            }
            throw new HttpRequestException("Request failed!");

        }

        public async Task<AccountDTO> GetAccount(string access)
        {
            HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access);

            var response = await HttpClient.GetAsync($"account/me");

            if (response.IsSuccessStatusCode)
            {
                var accountDTO = await response.Content.ReadFromJsonAsync<AccountDTO>() ?? throw new Exception("Failed get account!");

                return accountDTO;
            }
            throw new HttpRequestException("Request failed!");
        }

        public async Task<bool> DeleteReservation(ReservationDTO reservationDTO)
        {
            var result = await HttpClient.DeleteAsync($"reservation?{nameof(reservationDTO.DateReservation)}={reservationDTO.DateReservation}&{reservationDTO.RestaurantTableId}={reservationDTO.RestaurantTableId}");

            if (result.IsSuccessStatusCode)
            {
                return true;
            }
            throw new HttpRequestException("Request failed!");
        }

        public async Task<HttpResponseMessage> UpdateReservation(ReservationDTO reservationDTO)
        {
            var result = await HttpClient.PutAsJsonAsync("reservation", reservationDTO);

            if (result.IsSuccessStatusCode)
            {
                return result;
            }
            throw new HttpRequestException("Request failed!");
        }
    }
}
