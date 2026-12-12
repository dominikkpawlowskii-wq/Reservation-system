using Domain.Interfaces;

namespace Infrastructure.Repositories
{
    public class AccountRefreshTokenSetOfClaimsRepository(ReservationsContext reservationsContext) : IAccountRefreshTokenSetOfClaimsRepository
    {
        public async Task<AccountRefreshTokenSetOfClaims> CreateAsync(AccountRefreshTokenSetOfClaims entity)
        {
            await reservationsContext.AccountRefreshTokenSetOfClaims.AddAsync(entity);
            await reservationsContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(AccountRefreshTokenSetOfClaims entity)
        {
            reservationsContext.AccountRefreshTokenSetOfClaims.Remove(entity);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<AccountRefreshTokenSetOfClaims>> GetAllAsync()
        {
            return await reservationsContext.AccountRefreshTokenSetOfClaims.AsNoTracking()
                .ToListAsync();
        }

        public async Task<AccountRefreshTokenSetOfClaims?> GetByIdAsync(int id)
        {
            return await reservationsContext.AccountRefreshTokenSetOfClaims.AsNoTracking()
                .SingleOrDefaultAsync(setOfClaims => setOfClaims.AccountId == id);
        }

        public async Task UpdateAsync(AccountRefreshTokenSetOfClaims entity)
        {
            reservationsContext.AccountRefreshTokenSetOfClaims.Update(entity);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
