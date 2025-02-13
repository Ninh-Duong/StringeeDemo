using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using StringeeCallWeb.DTOs;
using StringeeCallWeb.Hubs;

namespace StringeeCallWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallController : ControllerBase
    {
        private readonly IHubContext<CallHub> _hubContext;

        public CallController(IHubContext<CallHub> hubContext
                            ) 
        {
            _hubContext = hubContext;
        }

        [HttpGet("log")]
        public async Task<IActionResult> GetCallLog([FromQuery] string callId, string accessToken)
        {
            string stringeeApiUrl = "https://api.stringee.com/v1/call/log";

            //string callId = null;

            //string accessToken = null;

            string paramsRequest = $"id={callId}"; 

            if (string.IsNullOrEmpty(callId))
            {
                return BadRequest(new { success = false, message = "CallId is required" });
            }

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("X-STRINGEE-AUTH", accessToken);

                var url = $"{stringeeApiUrl}?{paramsRequest}";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorDetails = await response.Content.ReadAsStringAsync();
                    return BadRequest(new { success = false, message = "Get call log failed", details = errorDetails });
                }

                var responseBody = await response.Content.ReadAsStringAsync();

               // var jsonResponse = JsonConvert.DeserializeObject<CallLogResponse.Root>(responseBody);

                //using var reader = new StreamReader(responseBody);

                //var body = await reader.ReadToEndAsync();

                // await _hubContext.Clients.All.SendAsync("CallLog", body);

                return Ok(responseBody);
            
            }
        }
    }
}
