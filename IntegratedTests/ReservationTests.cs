using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace IntegratedTests
{
    public class ReservationTests
    {
        public IRestaurantTableRepository? RestaurantTableRepository { get; set; }
        public IRestaurantAddressRepository? RestaurantAddressRepository { get; set; }
        public IRestaurantRepository? RestaurantRepository { get; set; }
        public IReservationRepository? ReservationRepository { get; set; }
        public SqliteConnection Connection { get; set; }
        public ReservationsContext ReservationContext { get; set; }
        public ReservationTests()
        {
            Connection = new SqliteConnection("Filename=:memory:");
            Connection.Open();

            var contextOptions = new DbContextOptionsBuilder<ReservationsContext>()
                .UseSqlite(Connection)
                .Options;

            ReservationContext = new ReservationsContext(contextOptions);

            ReservationRepository = new ReservationRepository(ReservationContext);
            RestaurantAddressRepository = new RestaurantAddressRepository(ReservationContext);
            RestaurantTableRepository = new RestaurantTableRepository(ReservationContext);
            RestaurantRepository = new RestaurantRepository(ReservationContext);
        }
        [Fact]
        public async Task Add_Reservation_ShouldNotAddSameReservation()
        {
            if (ReservationContext.Database.EnsureCreated())
            {
                var restaurant = new Restaurant
                {
                    Id = 1,
                    Description = "Test",
                    IconImage = "test.png",
                    Name = "Test",
                    OpeningTimes = "test opening times!",
                };

                var restaurantAddress = new RestaurantAddress
                {
                    DefaultTimeReservation = new TimeOnly(2,0,0),
                    ApartmentNumber = 1,
                    City = "test",
                    Id = 1,
                    Street = "test",
                    RestaurantId = 1,
                    Restaurant = restaurant,
                };

                var restaurantTable = new RestaurantTable
                {
                    Id = 1,
                    FeeForTable = 15.99m,
                    IsEnabled = 1,
                    NumberPlace = 1,
                    RestaurantAddressId = 1,
                    RestaurantAddress = restaurantAddress,
                };


                var account = new Account
                {
                    Id = 1,
                    Email = "Test",
                    FirstName = "Test",
                    LastName = "Test",
                    NumberOfPoints = 1,
                    Password = "Test",
                    Telephone = "Test",
                };
                var reservation = new Reservation
                {
                    AccountId = 1,
                    DateReservation = "12.12.2026",
                    HourStartReservation = "12:00",
                    HourEndReservation = "14:00",
                    Price = 15.99m,
                    RestaurantTableId = 1,
                    RestaurantTable = restaurantTable,
                    Account = account
                };

                var reservation1 = new Reservation
                {
                    AccountId = 1,
                    DateReservation = "12.12.2026",
                    HourStartReservation = "12:00",
                    HourEndReservation = "14:00",
                    Price = 25.99m,
                    RestaurantTableId = 1,
                };

                await ReservationRepository!.CreateAsync(reservation);

                ReservationContext.ChangeTracker.Clear();

                await Assert.ThrowsAsync<DbUpdateException>(async () =>
                {
                    await ReservationRepository.CreateAsync(reservation1);
                });
            }
        }
    }
}
