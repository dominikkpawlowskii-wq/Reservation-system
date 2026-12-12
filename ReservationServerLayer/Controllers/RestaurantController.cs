using Application.Exceptions;
using System.Security.Claims;

namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "access")]
    public class RestaurantController(IRestaurantService restaurantService,
        IAccountService accountService, ILogger<RestaurantController> logger) : ControllerBase
    {

        // GET: api/Restaurants
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Restaurant>>> GetRestaurants()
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

                return Ok(await restaurantService.GetAllRestaurantAsync());
            }
            catch (RestaurantListEmptyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // GET: api/Restaurants/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Restaurant>> GetRestaurant(int id)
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

                return Ok(await restaurantService.GetRestaurantAsync(id));
            }
            catch (RestaurantNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // PUT: api/Restaurants/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        public async Task<IActionResult> PutRestaurant(RestaurantDTO restaurantDTO)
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

                await restaurantService.UpdateRestaurantAsync (restaurantDTO);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;

            }
            catch(RestaurantNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }

            return NoContent();
        }

        // POST: api/Restaurants
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Restaurant>> PostRestaurant(RestaurantDTO restaurantDTO)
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

                var result = restaurantService.AddRestaurantAsync(restaurantDTO);

                return CreatedAtAction(nameof(GetRestaurant), new { id = result.Id }, result);
            }
            catch(RestaurantNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // DELETE: api/Restaurants/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRestaurant(int id)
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

                await restaurantService.DeleteRestaurantAsync(id);
            }
            catch(RestaurantNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }

            return NoContent();
        }
    }
}
