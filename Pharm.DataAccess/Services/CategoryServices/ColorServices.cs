using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class ColorServices : IColorServices
    {
        private readonly ApplicationDbContext _db;

        public ColorServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(Color entity)
        {
            _db.Colors.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<Color> GetAll()
        {
            IEnumerable<Color> query = _db.Colors;
            return query;
        }

        public Color GetFirstOrDefault(Expression<Func<Color, bool>> filter)
        {
            IQueryable<Color> query = _db.Colors;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Color entity)
        {
            _db.Colors.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Color> entities)
        {
            _db.Colors.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Color color)
        {
            _db.Colors.Update(color);
            _db.SaveChanges();
        }
    }
}
