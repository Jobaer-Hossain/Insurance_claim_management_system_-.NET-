using BLL.DTOs;
using DAL.Context;
using DAL.Models;
using System.Linq;

namespace BLL.Services
{
    public class AdminService
    {
        public static bool Login(AdminLoginDTO dto)
        {
            using (var db = new InsuranceDbContext())
            {
                return db.Admins.Any(a => a.Email == dto.Email && a.Password == dto.Password);
            }
        }
    }
}
