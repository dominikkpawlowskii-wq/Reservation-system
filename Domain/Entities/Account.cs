namespace Domain.Entities
{
    public partial class Account
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int NumberOfPoints { get; set; }
        [JsonIgnore]
        public ICollection<Reservation> Reservations { get; set; } = [];
    }
}
