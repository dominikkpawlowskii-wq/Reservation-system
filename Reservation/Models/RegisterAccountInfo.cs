namespace Reservation.Models
{
    public partial class RegisterAccountInfo : ObservableObject
    {
        [ObservableProperty]
        public partial string? FirstName { get; set; }
        [ObservableProperty]
        public partial string? LastName { get; set; }
        [ObservableProperty]
        public partial string? Telephone { get; set; }
        [ObservableProperty]
        public partial string? Email { get; set; }
        [ObservableProperty]
        public partial string? Password { get; set; }
        [ObservableProperty]
        public partial int? NumberOfPoints { get; set; }
    }
}
