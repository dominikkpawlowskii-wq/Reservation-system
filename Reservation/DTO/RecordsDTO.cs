using Reservation.Models;

namespace Reservation.DTO
{
    public record AuthenticationDTO(string Email, string Password);
    public record ReservationDTO(int AccountId, int RestaurantTableId, string DateReservation, string HourStartReservation, string HourEndReservation, decimal Price);

    public record AccountDTO(int Id, string FirstName, string LastName, string Telephone, string Email, int NumberOfPoints);
    public record CreateAccountDTO(string FirstName, string LastName, string Telefone, string Email, string Password)
    {
        public int NumberOfPoints { get; set; } = default;
    };
    public record TokensDTO(string AccessToken, string RefreshToken);
    public record ReservationForAccountDTO(int AccountId, int RestaurantTableId, string DateReservation, string HourStartReservation, string HourEndReservation, decimal Price, RestaurantTableInfo RestaurantTable);

    public record RestaurantTableDTO(int Id, int NumberPlace, int RestaurantAddressId, int IsEnabled, decimal FeeForTable);
    public record RestaurantAddressDTO(int Id, string Street, string City, int ApartmentNumber, TimeOnly DefaultTimeReservation, int RestaurantId);
    public record RestaurantImageDTO(int Id, string Image, int RestaurantId);
    public record RestaurantDTO(int Id, string Name, string OpeningTimes, string Description, string IconImage);
    public record RestaurantDetailsDTO(string Name, string OpeningTimes, string Description, string IconImage, ICollection<RestaurantAddressInfo> RestaurantAddresses, ICollection<RestaurantImageInfo> RestaurantImages);
}
