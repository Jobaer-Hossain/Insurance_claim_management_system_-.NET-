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
    public class ClaimApprovalService
    {
        static IRepo<ClaimApproval, int> repo = new ClaimApprovalRepo();

        public static List<ClaimApprovalDTO> Get()
        {
            var data = repo.Get();
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimApproval, ClaimApprovalDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<List<ClaimApprovalDTO>>(data);
        }

        public static ClaimApprovalDTO Get(int id)
        {
            var data = repo.Get(id);
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimApproval, ClaimApprovalDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<ClaimApprovalDTO>(data);
        }

        public static void Create(ClaimApprovalDTO dto)
        {
            using (var db = new DAL.Context.InsuranceDbContext())
            {
                var admin = db.Admins.FirstOrDefault(a => a.Id == dto.ApproverId);
                if (admin != null)
                {
                    dto.ApprovalDate = DateTime.Now;
                    dto.ApproverRole = admin.Role; 
                    dto.ApproverName = admin.Name;
                }
                else
                {
                    dto.ApprovalDate = DateTime.Now;
                    dto.ApproverRole = "Manager";
                    dto.ApproverName = "Tuhin";
                }
            }

            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimApprovalDTO, ClaimApproval>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<ClaimApproval>(dto);
            repo.Create(entity);
        }

        

        public static void Update(ClaimApprovalDTO dto)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimApprovalDTO, ClaimApproval>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<ClaimApproval>(dto);
            repo.Update(entity);
        }

        public static void Delete(int id)
        {
            repo.Delete(id);
        }
    }
}
