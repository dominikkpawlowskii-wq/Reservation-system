namespace Domain.Entities
{
    [PrimaryKey(nameof(AccountId))]
    public class AccountRefreshTokenSetOfClaims
    {
        public string? ClaimKey { get; set; }
        public int AccountId { get; set; }
    }
}
