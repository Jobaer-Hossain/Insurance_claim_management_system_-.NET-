using BLL.Utilities;
using System.Web.Http;

public class TestController : ApiController
{
    [HttpGet]
    [Route("test/sendmail")]
    public IHttpActionResult SendMail()
    {
        EmailHelper.SendEmail("recipient@example.com", "Test Mail", "Hello from Insurance Claims System!");
        return Ok("Email sent.");
    }
}


