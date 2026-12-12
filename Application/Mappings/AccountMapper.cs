namespace Application.Mappings
{
    public class AccountMapper : IAccountMapper
    {
        public Account MapToModel(AccountDTO accountDTO)
        {
            return new Account
            {
                Id = accountDTO.Id,
                FirstName = accountDTO.FirstName,
                LastName = accountDTO.LastName,
                Telephone = accountDTO.Telephone,
                Email = accountDTO.Email,
                NumberOfPoints = accountDTO.NumberOfPoints,
            };
        }

        public AccountDTO MapToDTO(Account account)
        {
            return new AccountDTO(account.Id, account.FirstName ?? "", account.LastName ?? "", account.Telephone ?? "", account.Email ?? "", account.NumberOfPoints);
        }

        public Account MapToModel(CreateAccountDTO createAccountDTO)
        {
            return new Account
            {
                FirstName = createAccountDTO.FirstName,
                LastName = createAccountDTO.LastName,
                Telephone = createAccountDTO.Telefone,
                Email = createAccountDTO.Email,
                Password = createAccountDTO.Password,
                NumberOfPoints = createAccountDTO.NumberOfPoints,
            };
        }

        public IEnumerable<AccountDTO> MapToDTO(IEnumerable<Account> accounts)
        {
            ICollection<AccountDTO> accountsDTO = [];

            foreach (var account in accounts)
            {
                AccountDTO accountDTO = MapToDTO(account);

                accountsDTO.Add(accountDTO);
            }

            return accountsDTO;
        }
    }
}
