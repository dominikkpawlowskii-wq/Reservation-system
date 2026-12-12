using Application.DTO;
using Application.Mappings;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;

namespace UnitTests;

public class AccountMoqTests
{

    [Fact]
    public async Task Add_MoqAccount_ShouldAddAccountSuccess()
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
        var createAccountDTO = new CreateAccountDTO(account.FirstName, account.LastName, account.Telephone, account.Email,account.Password ,account.NumberOfPoints);
        var accountMapper = new Mock<IAccountMapper>();
        var accountRepository = new Mock<IAccountRepository>();

        accountMapper.Setup(mapper => mapper.MapToModel(createAccountDTO)).Returns(account);
        
        accountRepository.Setup(service => service.CreateAsync(account)).ReturnsAsync(account);

        accountMapper.Setup(mapper => mapper.MapToDTO(account)).Returns(new AccountDTO(account.Id, account.FirstName, account.LastName, account.Telephone, account.Email, account.NumberOfPoints));

        IAccountService accountService = new AccountService(accountRepository.Object, accountMapper.Object);

        var result = await accountService.AddAccountAsync(createAccountDTO);

        Assert.NotNull(result);
        Assert.Equal(account.Id, result.Id);
        accountRepository.Verify(repository => repository.CreateAsync(account), Times.Once());
        accountMapper.Verify(mapper => mapper.MapToModel(createAccountDTO), Times.Once());
        accountMapper.Verify(mapper => mapper.MapToDTO(account), Times.Once());
    }
}
