// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IAuthenticationService authenticationService, ILogger<AuthenticationController> logger) : ControllerBase
    {
        // POST api/<AuthentifcationController>
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> PostAuthentication([FromBody] AuthenticationDTO authenticationDTO)
        {
            try
            {
                logger.LogInformation("Authentication attempt: email:{0}", authenticationDTO.Email);

                var tokensDTO = await authenticationService.GetTokens(authenticationDTO);

                return Ok(tokensDTO); 
            }
            catch(ArgumentException ex)
            {
                logger.LogInformation("Exception catching!");
                return Unauthorized(ex.Message);
                throw;
            }
        }
    }
}
