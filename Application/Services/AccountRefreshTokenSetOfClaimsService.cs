namespace Application.Services
{
    public class AccountRefreshTokenSetOfClaimsService(IAccountRefreshTokenSetOfClaimsRepository accountRefreshTokenSetOfClaimsRepository)
        : IAccountRefreshTokenSetOfClaimsService
    {

        public async Task<AccountRefreshTokenSetOfClaims> GetAccountRefreshSetOfClaimsAsync(int id)
        {
            return await accountRefreshTokenSetOfClaimsRepository.GetByIdAsync(id) ?? throw new Exception("Resource doesnt exist!");
        }

        public async Task AddAccountRefreshTokenSetOfClaimsAsync(AccountRefreshTokenSetOfClaims accountRefreshToken)
        {
            await accountRefreshTokenSetOfClaimsRepository.CreateAsync(accountRefreshToken);
        }

        public async Task UpdateAccountRefreshTokenSetOfClaimsAsync(AccountRefreshTokenSetOfClaims accountRefreshToken)
        {
            await accountRefreshTokenSetOfClaimsRepository.UpdateAsync(accountRefreshToken);
        }
    }
}
