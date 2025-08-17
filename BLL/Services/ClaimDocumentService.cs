using AutoMapper;
using BLL.DTOs;
using DAL.Models;
using DAL.Repos;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ClaimDocumentService
    {
        static IRepo<ClaimDocument, int> repo = new ClaimDocumentRepo();

        public static List<ClaimDocumentDTO> Get()
        {
            var data = repo.Get();
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDocument, ClaimDocumentDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<List<ClaimDocumentDTO>>(data);
        }

        public static ClaimDocumentDTO Get(int id)
        {
            var data = repo.Get(id);
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDocument, ClaimDocumentDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<ClaimDocumentDTO>(data);
        }

        public static void Create(ClaimDocumentDTO dto)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDocumentDTO, ClaimDocument>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<ClaimDocument>(dto);
            repo.Create(entity);
        }

        public static void Update(ClaimDocumentDTO dto)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDocumentDTO, ClaimDocument>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<ClaimDocument>(dto);
            repo.Update(entity);
        }

        public static void Delete(int id)
        {
            repo.Delete(id);
        }
        public static void UploadDocument(ClaimDocumentDTO dto)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDocumentDTO, ClaimDocument>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<ClaimDocument>(dto);
            repo.Create(entity);
        }

        public static List<ClaimDocumentDTO> GetDocumentsByClaim(int claimId)
        {
            var data = repo.Get().Where(d => d.ClaimId == claimId).ToList();
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDocument, ClaimDocumentDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<List<ClaimDocumentDTO>>(data);
        }
    }
}
