namespace Reservation.Models
{
    public partial class UserInput : ObservableObject
    {
        [ObservableProperty]
        public partial DateOnly Date {  get; set; }
        [ObservableProperty]
        public partial TimeOnly Time { get; set; }
        [ObservableProperty]
        public partial int NumberPlace { get; set; }
    }
}
