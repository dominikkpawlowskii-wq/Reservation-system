namespace Application.Services
{
    public class AccountService(IAccountRepository accountRepository, IAccountMapper accountMapper) : IAccountService
    {
        public async Task UpdateAccountAsync(AccountDTO accountDTO)
        {
            var account = accountMapper.MapToModel(accountDTO);

            account = await accountRepository.GetByIdAsync(account.Id)
         ?? throw new AccountNotFoundException("Account doesnt exist!");

            await accountRepository.UpdateAsync(account);
        }
        public async Task DeleteAccountAsync(int id)
        {
            var account = await accountRepository.GetByIdAsync(id)
                ?? throw new AccountNotFoundException("Account doesnt exist!");

            await accountRepository.DeleteAsync(account);
        }
        public async Task<AccountDTO> GetAccountAsync(int id)
        {
            var account = await accountRepository.GetByIdAsync(id);

            return account is null ? throw new AccountNotFoundException("Account doesnt exist!") : accountMapper.MapToDTO(account);
        }
        public async Task<AccountDTO> GetAccountAsync(int id, string email)
        {
            return accountMapper.MapToDTO(await accountRepository.GetByEmailAsync(id, email) ?? throw new AccountNotFoundException("Account doesnt exist!"));
        }
        public async Task<IEnumerable<AccountDTO>> GetAllAccountsAsync()
        {
            var accounts = await accountRepository.GetAllAsync();

            if (!accounts.Any())
                throw new AccountListEmptyException("List empty!");
            return accountMapper.MapToDTO(accounts);
        }

        private static bool CheckFormatEmail(string email)
        {
            string regex = @"^[^@\s]+@[^@\s]+\.(com|net|org|gov)$";
            return Regex.IsMatch(email, regex, RegexOptions.IgnoreCase);
        }

        private static bool IsStrongPassword(string password)
        {
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = Regex.IsMatch(password, @"[!@#$%^&*(),.?\:{ }|<>]");

            if (hasUpper && hasLower && hasDigit && hasSpecial)
                return true;

            return false;

        }

        public async Task<AccountDTO> AddAccountAsync(CreateAccountDTO entity)
        {
            if (entity.Password?.Length <= 8 && !CheckFormatEmail(entity.Email!) && !IsStrongPassword(entity.Password))
            {
                throw new ArgumentException("Validation incorrect!");
            }

            var account = accountMapper.MapToModel(entity);

            account.Password = BCrypt.Net.BCrypt.HashPassword(account.Password);

            account = await accountRepository.CreateAsync(account);

            return accountMapper.MapToDTO(account);
        }

        public async Task<AccountDTO> GetAccountAsync(string email)
        {
            var account = await accountRepository.GetByEmailAsync(email) ?? throw new AccountNotFoundException("Account doesnt exist!");

            return accountMapper.MapToDTO(account);
        }
    }
}
