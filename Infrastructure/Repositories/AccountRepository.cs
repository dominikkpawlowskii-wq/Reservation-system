namespace Infrastructure.Repositories
{
    public class AccountRepository(ReservationsContext reservationsContext) : 
        IAccountRepository
    {
        public async Task<Account> CreateAsync(Account entity)
        {
            await reservationsContext.Accounts.AddAsync(entity);
            await reservationsContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(Account entity)
        {
            reservationsContext.Accounts.Remove(entity);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Account>> GetAllAsync()
        {
            return await reservationsContext.Accounts.AsNoTracking()
                .ToListAsync();
        }

        public async Task<Account?> GetAsync(AuthenticationDTO entity)
        {
            return await reservationsContext.Accounts.AsNoTracking()
                .SingleOrDefaultAsync(account => account.Email == entity.Email);
        }

        public async Task<Account> GetByEmailAsync(int id, string email)
        {
            var account = await reservationsContext.Accounts.AsNoTracking()
                .SingleOrDefaultAsync(account => account.Id == id && account.Email == email) ?? new Account();

            return account;
        }

        public async Task<Account> GetByEmailAsync(string email)
        {
            var account = await reservationsContext.Accounts.AsNoTracking()
                .SingleOrDefaultAsync(account => account.Email == email) ?? new Account();

            return account;
        }

        public async Task<Account> GetByIdAsync(int id)
        {
            var account = await reservationsContext.Accounts.AsNoTracking()
                .SingleOrDefaultAsync(account => account.Id == id) ?? new Account();

            return account;
        }

        public async Task UpdateAsync(Account entity)
        {
            reservationsContext.Accounts.Update(entity);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
