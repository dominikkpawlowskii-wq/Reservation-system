namespace Application.Interfaces
{
    public interface IAccountRefreshTokenSetOfClaimsService
    {
        public Task<AccountRefreshTokenSetOfClaims> GetAccountRefreshSetOfClaimsAsync(int id);
        public Task AddAccountRefreshTokenSetOfClaimsAsync(AccountRefreshTokenSetOfClaims accountRefreshToken);
        public Task UpdateAccountRefreshTokenSetOfClaimsAsync(AccountRefreshTokenSetOfClaims accountRefreshToken);
    }
}
