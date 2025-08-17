using BLL.DTOs;
using BLL.Services;
using DAL.Context;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace InsuranceClaimManagements.Controllers
{
   // [RoutePrefix("api/claimdocuments")]
    public class ClaimDocumentController : ApiController
    {
        [HttpGet]
        [Route("api/claim-documents")]
        public HttpResponseMessage Get()
        {
            var data = ClaimDocumentService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("api/claim-documents/uploadDoc")]
        public HttpResponseMessage UploadDocument()
        {
            var httpRequest = HttpContext.Current.Request;

            if (httpRequest.Files.Count == 0)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "No file uploaded.");

            var file = httpRequest.Files[0];
            var claimIdStr = httpRequest.Form["ClaimId"];

            if (!int.TryParse(claimIdStr, out int claimId))
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid ClaimId");

            var allowedTypes = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!Array.Exists(allowedTypes, ext => ext == extension))
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Only PDF, PNG, JPG allowed.");

            var uploadsDir = HttpContext.Current.Server.MapPath("~/Uploads/");
            Directory.CreateDirectory(uploadsDir);

            var fileName = Guid.NewGuid() + extension;
            var fullPath = Path.Combine(uploadsDir, fileName);
            file.SaveAs(fullPath);

            using (var db = new InsuranceDbContext())
            {
                var doc = new DAL.Models.ClaimDocument
                {
                    ClaimId = claimId,
                    FileName = file.FileName,
                    FilePath = "/Uploads/" + fileName,
                    FileType = file.ContentType,
                    FileSize = file.ContentLength,
                    UploadedBy = "Admin",
                    UploadedDate = DateTime.Now
                };

                db.ClaimDocuments.Add(doc);
                db.SaveChanges();
            }

            return Request.CreateResponse(HttpStatusCode.OK, "File uploaded successfully.");
        }

        [HttpGet]
        [Route("api/claim-documents/{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ClaimDocumentService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("api/claim-documents")]
        public HttpResponseMessage Create(ClaimDocumentDTO dto)
        {
            ClaimDocumentService.Create(dto);
            return Request.CreateResponse(HttpStatusCode.Created);
        }

        [HttpPut]
        [Route("api/claim-documents")]
        public HttpResponseMessage Update(ClaimDocumentDTO dto)
        {
            ClaimDocumentService.Update(dto);
            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpDelete]
        [Route("api/claim-documents/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            ClaimDocumentService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK);
        }
    }
}
