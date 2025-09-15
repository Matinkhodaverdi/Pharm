using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class ScaleServices : IScaleServices
    {
        private readonly ApplicationDbContext _db;

        public ScaleServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ScaleVM entity)
        {
            _db.Scales.Add(entity.Scale);
            _db.SaveChanges();
        }

        public IEnumerable<Scale> GetAll()
        {
            IEnumerable<Scale> query = _db.Scales.Include(x => x.CountryCategory).Include(x => x.ScaleCategory).Include(x => x.Brand);
            return query;
        }

        public Scale GetFirstOrDefault(Expression<Func<Scale, bool>> filter)
        {
            IQueryable<Scale> query = _db.Scales;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Scale entity)
        {
            _db.Scales.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Scale> entities)
        {
            _db.Scales.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Scale obj)
        {
            var ObjScale = _db.Scales.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjScale != null)
            {
                ObjScale.Name = obj.Name;
                ObjScale.Description = obj.Description;
                ObjScale.Price = obj.Price;
                ObjScale.Weight = obj.Weight;
                ObjScale.Gender  = obj.Gender;
                if (ObjScale.Image != null)
                {
                    ObjScale.Image = obj.Image;
                }
                ObjScale.BrandId = obj.BrandId;
                ObjScale.CountryCategoryId = obj.CountryCategoryId;
                ObjScale.ScaleCategoryId = obj.ScaleCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
