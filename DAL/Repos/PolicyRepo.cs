using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class PolicyRepo : Repo, IRepo<Policy, int>
    {
        public void Create(Policy obj)
        {
            db.Policies.Add(obj);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var exobj = Get(id);
            db.Policies.Remove(exobj);
            db.SaveChanges();
        }

        public List<Policy> Get()
        {
            return db.Policies.ToList();
        }

        public Policy Get(int id)
        {
            return db.Policies.Find(id);
        }

        public void Update(Policy obj)
        {
            var exobj = Get(obj.PolicyId);
            db.Entry(exobj).CurrentValues.SetValues(obj);
            db.SaveChanges();
        }
    }
}
