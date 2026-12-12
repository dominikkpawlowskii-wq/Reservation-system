using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IAccountRepository
    {
        public Task<IEnumerable<Account>> GetAllAsync();
        public Task<Account> GetByIdAsync(int id);
        public Task<Account> GetByEmailAsync(int id, string email);
        public Task<Account> GetByEmailAsync(string email);
        public Task<Account> CreateAsync(Account account);
        public Task UpdateAsync(Account account);
        public Task DeleteAsync(Account account);
    }
}
