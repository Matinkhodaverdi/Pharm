using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class OptometryServices : IOptometryServices
    {
        private readonly ApplicationDbContext _db;

        public OptometryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(OptometryVM entity)
        {
            _db.Optometries.Add(entity.Optometry);
            _db.SaveChanges();
        }

        public IEnumerable<Optometry> GetAll()
        {
            IEnumerable<Optometry> query = _db.Optometries.Include(x => x.OptometryCategory).Include(x => x.CountryCategory).Include(x => x.Brand);
            return query;
        }

        public Optometry GetFirstOrDefault(Expression<Func<Optometry, bool>> filter)
        {
            IQueryable<Optometry> query = _db.Optometries;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Optometry entity)
        {
            _db.Optometries.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Optometry> entities)
        {
            _db.Optometries.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Optometry obj)
        {
            var ObjOptometry = _db.Optometries.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjOptometry != null)
            {
                ObjOptometry.Name = obj.Name;
                ObjOptometry.Description = obj.Description;
                ObjOptometry.Price = obj.Price;
                ObjOptometry.Screen = obj.Screen;
                ObjOptometry.width = obj.width;
                if (ObjOptometry.Image != null)
                {
                    ObjOptometry.Image = obj.Image;
                }
                ObjOptometry.BrandId = obj.BrandId;
                ObjOptometry.OptometryCategoryId = obj.OptometryCategoryId;
                ObjOptometry.CountryCategoryId = obj.CountryCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
