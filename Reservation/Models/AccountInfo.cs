namespace Reservation.Models
{
    public partial class AccountInfo : ObservableObject
    {
        [ObservableProperty]
        public partial int Id { get; set; }
        [ObservableProperty]
        public partial string? FirstName { get; set; }
        [ObservableProperty]
        public partial string? LastName { get; set; }
        [ObservableProperty]
        public partial string? Telephone { get; set; }
        [ObservableProperty]
        public partial string? Email { get; set; }
        [ObservableProperty]
        public partial int NumberOfPoints { get; set; }
        public string FullName => FirstName + " " + LastName;
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}
