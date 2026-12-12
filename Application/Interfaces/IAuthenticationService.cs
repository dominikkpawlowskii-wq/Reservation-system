namespace Application.Interfaces
{
    public interface IAuthenticationService
    {
        public Task<TokensDTO> GetTokens(AuthenticationDTO authentication);
        public string GenerateJwtAccessToken(Account account);
        public (string,string) GenerateJwtRefreshToken(Account account);
        public bool PasswordVerify(string password, string hash);
    }
}
