using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services.CategoryServices
{
    public class SlimmingBeltCategoryServices : ISlimmingBeltCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public SlimmingBeltCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(SlimmingBeltCategory entity)
        {
            _db.SlimmingBeltCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<SlimmingBeltCategory> GetAll()
        {
            IEnumerable<SlimmingBeltCategory> query = _db.SlimmingBeltCategories;
            return query;
        }

        public SlimmingBeltCategory GetFirstOrDefault(Expression<Func<SlimmingBeltCategory, bool>> filter)
        {
            IQueryable<SlimmingBeltCategory> query = _db.SlimmingBeltCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(SlimmingBeltCategory entity)
        {
            _db.SlimmingBeltCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(SlimmingBeltCategory slimmingBelt)
        {
           _db.SlimmingBeltCategories.Update(slimmingBelt); 
            _db.SaveChanges();
        }
    }
}
