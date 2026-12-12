using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IAccountRefreshTokenSetOfClaimsRepository
    {
        public Task<AccountRefreshTokenSetOfClaims> CreateAsync(AccountRefreshTokenSetOfClaims entity);
        public Task DeleteAsync(AccountRefreshTokenSetOfClaims entity);
        public Task<IEnumerable<AccountRefreshTokenSetOfClaims>> GetAllAsync();
        public Task<AccountRefreshTokenSetOfClaims?> GetByIdAsync(int id);
        public Task UpdateAsync(AccountRefreshTokenSetOfClaims entity);
    }
}
