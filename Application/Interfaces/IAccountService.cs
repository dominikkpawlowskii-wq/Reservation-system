namespace Application.Interfaces
{
    public interface IAccountService
    {
        public Task<AccountDTO> AddAccountAsync(CreateAccountDTO createAccountDTO);
        public Task<IEnumerable<AccountDTO>> GetAllAccountsAsync();
        public Task<AccountDTO> GetAccountAsync(int id);
        public Task<AccountDTO> GetAccountAsync(int id, string email);
        public Task<AccountDTO> GetAccountAsync(string email);
        public Task UpdateAccountAsync(AccountDTO accountDTO);
        public Task DeleteAccountAsync(int id);
    }
}
