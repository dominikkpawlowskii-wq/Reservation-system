using Application.Exceptions;
using System.Security.Claims;

namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "access")]
    public class RestaurantAddressController(IRestaurantAddressService restaurantAddressService,
        IAccountService accountService, ILogger<RestaurantAddressController> logger) : ControllerBase
    {

        // GET: api/AdressRestaurants
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RestaurantAddress>>> GetAdressesRestaurant()
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                return Ok(await restaurantAddressService.GetAllRestaurantAdressesAsync());
            }
            catch (RestaurantAddressListEmptyException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // GET: api/AdressRestaurants/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RestaurantAddress>> GetAdressRestaurant([FromRoute]int id)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                return Ok(await restaurantAddressService.GetRestaurantAddressAsync(id));
            }
            catch (RestaurantAddressNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        public async Task<IActionResult> PutRestaurantAddress( [FromBody] RestaurantAddressDTO restaurantAddressDTO)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                await restaurantAddressService.UpdateRestaurantAddressAsync(restaurantAddressDTO);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogInformation("Exception catching!");
                return BadRequest(ex.Message);
                throw;
            }
            catch(RestaurantAddressNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }

            return NoContent();
        }

        // POST: api/AdressRestaurants
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RestaurantAddress>> PostAdressRestaurant(RestaurantAddressDTO restaurantAddressDTO)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var account = await accountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

                if (account is null)
                    return NotFound("Resource not found!");

                var restaurantAddressDto = restaurantAddressService.AddRestaurantAddressAsync(restaurantAddressDTO);

                return CreatedAtAction(nameof(GetAdressRestaurant), new { id = restaurantAddressDto.Id }, restaurantAddressDto);
            }
            catch(RestaurantAddressNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }

        // DELETE: api/AdressRestaurants/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdressRestaurant(int id)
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

                await restaurantAddressService.DeleteRestaurantAddressAsync(id);
            }
            catch (RestaurantAddressNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            } 

            return NoContent();
        }
    }
}
