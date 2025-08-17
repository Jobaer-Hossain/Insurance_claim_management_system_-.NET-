using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class ClaimRepo : Repo, IRepo<Claim, int>
    {
        public void Create(Claim obj)
        {
            db.Claims.Add(obj);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var exobj = Get(id);
            db.Claims.Remove(exobj);
            db.SaveChanges();
        }

        public List<Claim> Get()
        {
            return db.Claims.ToList();
        }

        public Claim Get(int id)
        {
            return db.Claims.Find(id);
        }

        public void Update(Claim obj)
        {
            var exobj = Get(obj.ClaimId);
            db.Entry(exobj).CurrentValues.SetValues(obj);
            db.SaveChanges();
        }
    }
}
