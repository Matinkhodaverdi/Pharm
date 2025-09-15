using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class AroundTheChestServices : IAroundTheChestServices
    {
        private readonly ApplicationDbContext _db;

        public AroundTheChestServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(AroundTheChest entity)
        {
            _db.AroundTheChests.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<AroundTheChest> GetAll()
        {
            IEnumerable<AroundTheChest> query = _db.AroundTheChests;
            return query;
        }

        public AroundTheChest GetFirstOrDefault(Expression<Func<AroundTheChest, bool>> filter)
        {
            IQueryable<AroundTheChest> query = _db.AroundTheChests;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(AroundTheChest entity)
        {
            _db.AroundTheChests.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<AroundTheChest> entities)
        {
            _db.AroundTheChests.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(AroundTheChest aroundTheChest)
        {
            _db.AroundTheChests.Update(aroundTheChest);
            _db.SaveChanges();
        }
    }
}
