using DAL.Models;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class ClaimDocumentRepo : Repo, IRepo<ClaimDocument, int>
    {
        public void Create(ClaimDocument obj)
        {
            db.ClaimDocuments.Add(obj);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var exobj = Get(id);
            db.ClaimDocuments.Remove(exobj);
            db.SaveChanges();
        }

        public List<ClaimDocument> Get()
        {
            return db.ClaimDocuments.ToList();
        }

        public ClaimDocument Get(int id)
        {
            return db.ClaimDocuments.Find(id);
        }

        public void Update(ClaimDocument obj)
        {
            var exobj = Get(obj.DocumentId);
            db.Entry(exobj).CurrentValues.SetValues(obj);
            db.SaveChanges();
        }
    }
}
