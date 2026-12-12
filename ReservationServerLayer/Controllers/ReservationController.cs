using Application.Exceptions;
using Serilog.Core;
using System.Security.Claims;

namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "access")]
    public class ReservationController(IReservationService reservationService,
        IAccountService accountService, ILogger<ReservationController> logger) : ControllerBase
    {
        // GET: api/Reservations
        [HttpGet]
        public async Task<IActionResult> GetReservations()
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

                var Reservations = await reservationService.GetAllReservationsAsync();
                return Ok(Reservations);
            }
            catch (ReservationListEmptyException ex)
            {
                logger.LogInformation("Exception catching!");
                return BadRequest(ex.Message);
                throw;
            }
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetReservationsforAccount([FromRoute] int id)
        {
            try
            {
                Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
                Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

                if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                    return NotFound("Resource not found!");

                var reservationDTO = await reservationService.GetReservationsForAccountAsync(id);

                return Ok(reservationDTO);
            }
            catch (ReservationListEmptyException ex)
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
        }

        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        public async Task<IActionResult> PutReservation([FromBody] ReservationDTO reservationDTO)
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

                await reservationService.UpdateReservationAsync(reservationDTO);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogInformation("Exception catching!");
                return BadRequest(ex.Message);
                throw;
            }
            catch (ReservationNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }

            return NoContent();
        }

        // POST: api/Reservations
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> PostReservation([FromBody] ReservationDTO reservationDTO)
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

                var reservDTO = await reservationService.AddReservationAsync(reservationDTO);
                return CreatedAtAction(nameof(GetReservations), new { id = reservDTO.RestaurantTableId }, reservDTO);
            }
            catch (DbUpdateException ex)
            {
                logger.LogInformation("Exception catching!");
                return Conflict(ex.Message);
                throw;
            }
            catch (ArgumentException ex)
            {
                logger.LogInformation("Exception catching!");
                return BadRequest(ex.Message);
                throw;
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteReservation([FromQuery] string dateReservation, [FromQuery] int restaurantTableId)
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

                await reservationService.DeleteReservationAsync(dateReservation, restaurantTableId);

                return NoContent();
            }
            catch (ReservationNotFoundException ex)
            {
                logger.LogInformation("Exception catching!");
                return NotFound(ex.Message);
                throw;
            }
        }
    }
}
