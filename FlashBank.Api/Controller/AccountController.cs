using FlashBank.Application.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace FlashBank.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    //[EnableCors("CustomCorsPolicy")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }


        //[ServiceFilter(typeof(BasicAuthFilter))]
        [HttpGet("{accountId}/history")]
        public async Task<IActionResult> GetHistory(string accountId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            //_logger.LogInformation("Start: SearchFiles - Email: {Limit}", request.Limit);
            var result = await _accountService.GetHistoryQuery(accountId, page, pageSize, startDate, endDate);

            return Ok(result);
        }
    }
}
