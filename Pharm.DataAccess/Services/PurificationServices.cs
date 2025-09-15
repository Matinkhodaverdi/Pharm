using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class PurificationServices : IPurificationServices
    {
        private readonly ApplicationDbContext _db;

        public PurificationServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PurificationVM entity)
        {
            _db.Purifications.Add(entity.Purification);
            _db.SaveChanges();
        }

        public IEnumerable<Purification> GetAll()
        {
            IEnumerable<Purification> query = _db.Purifications.Include(x => x.CountryCategory).Include(x => x.PurificationCategory).Include(x => x.Brand);
            return query;
        }

        public Purification GetFirstOrDefault(Expression<Func<Purification, bool>> filter)
        {
            IQueryable<Purification> query = _db.Purifications;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Purification entity)
        {
            _db.Purifications.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Purification> entities)
        {
            _db.Purifications.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Purification obj)
        {
            var ObjPurification = _db.Purifications.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjPurification != null)
            {
                ObjPurification.Name = obj.Name;
                ObjPurification.Description = obj.Description;
                ObjPurification.Price = obj.Price;
                ObjPurification.Gender = obj.Gender;
                ObjPurification.Weight = obj.Weight;
                if (ObjPurification.Image != null)
                {
                    ObjPurification.Image = obj.Image;
                }
                ObjPurification.BrandId = obj.BrandId;
                ObjPurification.CountryCategoryId = obj.CountryCategoryId;
                ObjPurification.PurificationCategoryId = obj.PurificationCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
