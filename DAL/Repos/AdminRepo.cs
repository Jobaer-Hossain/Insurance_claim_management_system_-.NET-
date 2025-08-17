using DAL.Models;
using DAL.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace DAL.Repos
{
    public class AdminRepo : Repo, IRepo<Admin, int>
    {
        public void Create(Admin obj)
        {
            db.Admins.Add(obj);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var ex = Get(id);
            db.Admins.Remove(ex);
            db.SaveChanges();
        }

        public List<Admin> Get()
        {
            return db.Admins.ToList();
        }

        public Admin Get(int id)
        {
            return db.Admins.Find(id);
        }

        public void Update(Admin obj)
        {
            var ex = Get(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            db.SaveChanges();
        }

        public Admin GetByEmail(string email)
        {
            return db.Admins.FirstOrDefault(a => a.Email == email);
        }
    }
}
