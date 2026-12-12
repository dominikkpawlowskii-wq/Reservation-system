using Application.Exceptions;
using System.Security.Claims;

namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "access")]
    public class AccountController(IAccountService accountService, ILogger<AccountController> logger) : ControllerBase
    {
        // GET: api/Accounts
        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || claimEmail is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                var accounts = await accountService.GetAllAccountsAsync();

                return Ok(accounts);
            }
            catch (AccountListEmptyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // GET: api/Accounts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount([FromRoute] int id)
        {

            try
            {

                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || claimEmail is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(id, claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                return Ok(account);
            }
            catch (AccountNotFoundException ex)
            {
                logger.LogInformation(ex, "Account doesnt exist!");
                return NotFound(ex.Message);
                throw;
            }
        }
        [HttpGet]
        [Route("me")]
        public async Task<IActionResult> GetAccount()
        {    
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || claimEmail is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                return Ok(account);
            }
            catch (AccountNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        public async Task<IActionResult> PutAccount([FromBody] AccountDTO accountDTO)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || claimEmail is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                await accountService.UpdateAccountAsync(accountDTO);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
            catch(AccountNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }

            return NoContent();
        }

        // POST: api/Accounts
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> PostAccount([FromBody] CreateAccountDTO createAccountDTO)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || claimEmail is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");
                var accountDTO = await accountService.AddAccountAsync(createAccountDTO);

                return CreatedAtAction(nameof(GetAccount), new { id = accountDTO?.Id }, accountDTO);
            }
            catch (AccountNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // DELETE: api/Accounts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccount([FromRoute] int id)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || claimEmail is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                await accountService.DeleteAccountAsync(id);
                return NoContent();
            }
            catch (AccountNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }
    }
}
