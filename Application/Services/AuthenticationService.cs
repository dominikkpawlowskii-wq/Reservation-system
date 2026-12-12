namespace Application.Services
{
    public class AuthenticationService(IConfiguration configuration, IAccountRepository accountRepository
        , IAccountRefreshTokenSetOfClaimsService accountRefreshTokenSetOfClaimsService) : IAuthenticationService
    {
        public async Task<TokensDTO> GetTokens(AuthenticationDTO authentication)
        {
            Account account = await accountRepository.GetByEmailAsync(authentication.Email);
            var passwordMatch = PasswordVerify(authentication.Password!, account.Password!);

            var AccessToken = GenerateJwtAccessToken(account);

            (string claimKey, var RefreshToken) = GenerateJwtRefreshToken(account!);

            if (passwordMatch)
            {

                AccountRefreshTokenSetOfClaims accountRefreshTokenSetOfClaims = await accountRefreshTokenSetOfClaimsService.GetAccountRefreshSetOfClaimsAsync(account.Id);

                if (accountRefreshTokenSetOfClaims is not null)
                {
                    accountRefreshTokenSetOfClaims.ClaimKey = claimKey;

                    await accountRefreshTokenSetOfClaimsService.UpdateAccountRefreshTokenSetOfClaimsAsync(accountRefreshTokenSetOfClaims);
                }
                else
                {

                    accountRefreshTokenSetOfClaims = new()
                    {
                        ClaimKey = claimKey,
                        AccountId = account!.Id
                    };

                    await accountRefreshTokenSetOfClaimsService.AddAccountRefreshTokenSetOfClaimsAsync(accountRefreshTokenSetOfClaims);

                }
                return new(AccessToken, RefreshToken);
            }
            else
            {
                throw new ArgumentException("Invalid login or password!");
            }

        }

        public string GenerateJwtAccessToken(Account account)
        {
            Claim[] claims = [
                new Claim("sub", Convert.ToString(account.Id)),
                new Claim("email", account.Email!),
                ];

            var secretKey = configuration["JwtSecurityKey"];
            var sequrityKey = Encoding.UTF8.GetBytes(secretKey ?? "");
            var symetricKey = new SymmetricSecurityKey(sequrityKey);
            var signingCredentials = new SigningCredentials(symetricKey, SecurityAlgorithms.HmacSha256);

            var jwtSequrityToken = new JwtSecurityToken(
                signingCredentials: signingCredentials,
                issuer: configuration["Issuer"],
                audience: "access",
                expires: DateTime.UtcNow.AddMinutes(10),
                claims: claims);

            return new JwtSecurityTokenHandler().WriteToken(jwtSequrityToken);
        }


        public bool PasswordVerify(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        public (string, string) GenerateJwtRefreshToken(Account account)
        {
            byte[] bytes = new byte[32];
            using var rgn = RandomNumberGenerator.Create();

            rgn.GetBytes(bytes);

            string claimKey = Convert.ToBase64String(bytes);

            Claim[] claims = [
                new Claim("sub", Convert.ToString(account.Id)),
                new Claim("email", account.Email!),
                new Claim("refresh", claimKey)
                ];
                    

            var secretKey = configuration["JwtSecurityKey"];
            var sequrityKey = Encoding.UTF8.GetBytes(secretKey ?? "");
            var symetricKey = new SymmetricSecurityKey(sequrityKey);
            var signingCredentials = new SigningCredentials(symetricKey, SecurityAlgorithms.HmacSha256);

            var jwtSequrityToken = new JwtSecurityToken(
                signingCredentials: signingCredentials,
                issuer: configuration["Issuer"],
                audience: "refresh",
                expires: DateTime.UtcNow.AddMinutes(240),
                claims: claims);

            return (claimKey, new JwtSecurityTokenHandler().WriteToken(jwtSequrityToken));
        }

    }

}
