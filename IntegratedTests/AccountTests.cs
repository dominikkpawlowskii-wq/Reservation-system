using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace IntegratedTests
{
    public class AccountTests
    {
        public IAccountRepository AccountRepository { get; set; }
        public SqliteConnection Connection { get; set; }
        public ReservationsContext ReservationContext { get; set; }
        public AccountTests()
        {
            Connection = new SqliteConnection("Filename=:memory:");
            Connection.Open();

            var contextOptions = new DbContextOptionsBuilder<ReservationsContext>()
                .UseSqlite(Connection)
                .Options;

            ReservationContext = new ReservationsContext(contextOptions);

            AccountRepository = new AccountRepository(ReservationContext);
        }
        [Fact]
        public async Task Add_Account_ShouldAddAccountSuccess()
        {
            if(ReservationContext.Database.EnsureCreated())
            {
                var account = new Account
                {
                    Id = 1,
                    Email = "example@gmail.com",
                    FirstName = "Test",
                    LastName = "Test",
                    NumberOfPoints = 0,
                    Password = "123456789",
                    Telephone = "555555555"
                };

                await AccountRepository.CreateAsync(account);

                var result = await AccountRepository.GetAllAsync();

                var accountResult = result.FirstOrDefault();


                Assert.Equal(accountResult?.Email, account.Email);
            }
        }
        [Fact]
        public async Task Get_Account_ShouldNotGetAccountSuccess()
        {
            if (ReservationContext.Database.EnsureCreated())
            {
                var account = new Account
                {
                    Id = 1,
                    Email = "example@gmail.com",
                    FirstName = "Test",
                    LastName = "Test",
                    NumberOfPoints = 0,
                    Password = "123456789",
                    Telephone = "555555555"
                };

                await AccountRepository.CreateAsync(account);

                var result = await AccountRepository.GetByIdAsync(10);


                Assert.NotEqual(result.Email, account.Email);
            }
        }
    }
}
