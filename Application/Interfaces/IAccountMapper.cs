namespace Application.Interfaces
{
    public interface IAccountMapper
    {
        public Account MapToModel(CreateAccountDTO createAccountDTO);
        public AccountDTO MapToDTO(Account account);
        public Account MapToModel(AccountDTO accountDTO);
        public IEnumerable<AccountDTO> MapToDTO(IEnumerable<Account> accounts);
    }
}
