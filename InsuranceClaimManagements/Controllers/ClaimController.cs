using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebAPIAppLayer.Controllers
{
    public class ClaimController : ApiController
    {
        [HttpGet]
        [Route("api/claims")]
        public HttpResponseMessage Get()
        {
            var data = ClaimService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("api/claims/{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ClaimService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("api/claims")]
        public HttpResponseMessage Create(ClaimDTO dto)
        {
            ClaimService.Create(dto);
            return Request.CreateResponse(HttpStatusCode.Created);
        }

        [HttpPut]
        [Route("api/claims")]
        public HttpResponseMessage Update(ClaimDTO dto)
        {
            ClaimService.Update(dto);
            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpDelete]
        [Route("api/claims/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            ClaimService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpPost]
        [Route("api/claims/filter")]
        public HttpResponseMessage Filter(ClaimFilterDTO filter)
        {
            var data = ClaimService.FilterClaims(filter);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}

