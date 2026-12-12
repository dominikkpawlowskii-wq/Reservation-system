// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
using System.Security.Claims;

namespace ReservationServerLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "access")]
    public class PaypalController : ControllerBase
    {
        public IPaypalService PaypalApi { get; set; }
        public IConfiguration Configuration { get; set; }
        public IAccountService AccountService { get; set; }
        public PaypalController(IConfiguration configuration, IPaypalService paypalApi, IAccountService accountService)
        {
            Configuration = configuration;
            PaypalApi = paypalApi;
            AccountService = accountService;

            string CId = Configuration.GetSection("PaypalData:PaypalClientId").Value!;
            string SKey = Configuration.GetSection("PaypalData:PaypalSecretKey").Value!;
            PaypalApi.ConfigurePaypalApi(CId, SKey);
        }

        [HttpPost]
        [Route("order")]
        public async Task<IActionResult> CreateOrder([FromBody] ReservationDTO reservationDTO)
        {
            Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
            Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

            if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                return NotFound("Resource not found!");

            var account = await AccountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

            if (account is null)
                return NotFound("Resource not found!");

            ApiResponse<Order> result = await PaypalApi.CreateOrderByPaypal(reservationDTO);

            if (result.StatusCode == 200 && result.Data.Status == OrderStatus.PayerActionRequired)
            {
                return Ok(result);
            }
            return BadRequest();
        }
        [HttpGet]
        [Route("capture/{OrderId}")]
        public async Task<IActionResult> CaptureOrder([FromRoute] string OrderId)
        {
            Claim claimId = User.Claims.SingleOrDefault(claim => claim.Type == "sub")!;
            Claim claimEmail = User.Claims.SingleOrDefault(claim => claim.Type == "email")!;

            if (claimId is null || string.IsNullOrWhiteSpace(claimEmail.Value))
                return NotFound("Resource not found!");

            var account = await AccountService.GetAccountAsync(Convert.ToInt32(claimId.Value), claimEmail.Value);

            if (account is null)
                return NotFound("Resource not found!");

            ApiResponse<Order> result = await PaypalApi.CapturePayment(OrderId!);

            if (result.StatusCode == 201)
            {
                return Ok(result);
            }
            return BadRequest();
        }


    }
}
