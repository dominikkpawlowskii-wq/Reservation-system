using Application.Exceptions;
using System.Security.Claims;

namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "access")]
    public class RestaurantImageController(IRestaurantImageService restaurantImageService,
        IAccountService accountService, ILogger<RestaurantImageController> logger) : ControllerBase
    {

        // GET: api/RestaurantImages
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RestaurantImage>>> GetRestaurantImages()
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

                return Ok(await restaurantImageService.GetAllRestaurantImagesAsync());
            }
            catch (RestaurantImageListEmptyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // GET: api/RestaurantImages/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RestaurantImage>> GetRestaurantImage(int id)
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

                return Ok(await restaurantImageService.GetRestaurantImageAsync(id));
            }
            catch (RestaurantImageNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        public async Task<IActionResult> PutRestaurantImage(RestaurantImageDTO restaurantImageDTO)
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

                await restaurantImageService.UpdateRestaurantImageAsync(restaurantImageDTO);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
            catch(RestaurantImageNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }

            return NoContent();
        }

        // POST: api/RestaurantImages
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RestaurantImage>> PostRestaurantImage(RestaurantImageDTO restaurantImageDTO)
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

                var result = await restaurantImageService.AddRestaurantImageAsync(restaurantImageDTO);

                return CreatedAtAction(nameof(GetRestaurantImage), new { id = result.Id }, result);
            }
            catch(Exception ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // DELETE: api/RestaurantImages/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRestaurantImage(int id)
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

                await restaurantImageService.GetRestaurantImageAsync(id);
            }
            catch (RestaurantImageNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
            return NoContent();
        }
    }
}
