using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using BLL.Utilities;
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
    public class ClaimService
    {
        static IRepo<Claim, int> repo = new ClaimRepo();

        public static List<ClaimDTO> Get()
        {
            var data = repo.Get();
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Claim, ClaimDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<List<ClaimDTO>>(data);
        }

        public static ClaimDTO Get(int id)
        {
            var data = repo.Get(id);
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Claim, ClaimDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<ClaimDTO>(data);
        }
        private static string GetEmailById(int customerId)
        {
            using (var db = new DAL.Context.InsuranceDbContext())
            {
                var customer = db.Customers.FirstOrDefault(c => c.CustomerId == customerId);
                return customer?.Email;
            }
        }


        public static void Create(ClaimDTO dto)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDTO, Claim>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<Claim>(dto);
            entity.ClaimDate = DateTime.Now;

            repo.Create(entity);

            var customerEmail = GetEmailById(dto.CustomerId);
            EmailHelper.SendEmail(
                customerEmail,
                "Claim Submitted Successfully",
                $"Dear Customer,<br/>Your claim <b>{dto.ClaimNumber}</b> has been submitted successfully."
            );
        }

        public static void Update(ClaimDTO dto)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<ClaimDTO, Claim>());
            var mapper = new Mapper(config);
            var entity = mapper.Map<Claim>(dto);
            repo.Update(entity);
        }

        public static void Delete(int id)
        {
            repo.Delete(id);
        }

        public static List<ClaimDTO> FilterClaims(ClaimFilterDTO filter)
        {
            var data = repo.Get();

            if (filter.CustomerId.HasValue)
                data = data.Where(c => c.CustomerId == filter.CustomerId.Value).ToList();

            if (filter.PolicyId.HasValue)
                data = data.Where(c => c.PolicyId == filter.PolicyId.Value).ToList();

            if (filter.ClaimStatus.HasValue)
                data = data.Where(c => (int)c.Status == filter.ClaimStatus.Value).ToList();

            if (filter.FromDate.HasValue)
                data = data.Where(c => c.ClaimDate >= filter.FromDate.Value).ToList();

            if (filter.ToDate.HasValue)
                data = data.Where(c => c.ClaimDate <= filter.ToDate.Value).ToList();

            var config = new MapperConfiguration(cfg => cfg.CreateMap<Claim, ClaimDTO>());
            var mapper = new Mapper(config);
            return mapper.Map<List<ClaimDTO>>(data);
        }
    }
}
