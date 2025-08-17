using System.Net;
using System.Net.Http;
using System.Web.Http;
using BLL.DTOs;
using BLL.Services;

namespace WebAPIAppLayer.Controllers
{
    public class DefaultAdminController : ApiController
    {
        [HttpPost]
        [Route("api/admin/login")]
        public HttpResponseMessage AdminLogin(AdminLoginDTO dto)
        {
            var isValid = AdminService.Login(dto);

            if (!isValid)
                return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid username or password");

            return Request.CreateResponse(HttpStatusCode.OK, "Login successful");
        }
    }
}
