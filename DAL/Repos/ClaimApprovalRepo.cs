using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class ClaimApprovalRepo : Repo, IRepo<ClaimApproval, int>
    {
        public void Create(ClaimApproval obj)
        {
            db.ClaimApprovals.Add(obj);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var exobj = Get(id);
            db.ClaimApprovals.Remove(exobj);
            db.SaveChanges();
        }

        public List<ClaimApproval> Get()
        {
            return db.ClaimApprovals.ToList();
        }

        public ClaimApproval Get(int id)
        {
            return db.ClaimApprovals.Find(id);
        }

        public void Update(ClaimApproval obj)
        {
            var exobj = Get(obj.ApprovalId);
            db.Entry(exobj).CurrentValues.SetValues(obj);
            db.SaveChanges();
        }
    }
}
