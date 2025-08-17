using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace InsuranceClaimManagements.Controllers
{
    public class ClaimApprovalController : ApiController
    {
        [HttpGet]
        [Route("api/claimApprovals")]
        public HttpResponseMessage Get()
        {
            var data = ClaimApprovalService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("api/claimApprovals/{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ClaimApprovalService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("api/claimApprovals")]
        public HttpResponseMessage Create(ClaimApprovalDTO dto)
        {
            ClaimApprovalService.Create(dto);
            return Request.CreateResponse(HttpStatusCode.Created);
        }

        [HttpPut]
        [Route("api/claimApprovals")]
        public HttpResponseMessage Update(ClaimApprovalDTO dto)
        {
            ClaimApprovalService.Update(dto);
            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpDelete]
        [Route("api/claimApprovals/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            ClaimApprovalService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK);
        }
    }
}
