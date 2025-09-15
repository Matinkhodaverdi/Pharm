using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class PressureServices : IPressureServices
    {
        private readonly ApplicationDbContext _db;

        public PressureServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PressureVM entity)
        {
            _db.Pressures.Add(entity.Pressure);
            _db.SaveChanges();
        }

        public IEnumerable<Pressure> GetAll()
        {
            IEnumerable<Pressure> query = _db.Pressures.Include(x => x.CountryCategory).Include(x => x.PressureCategory).Include(x => x.Brand);
            return query;
        }

        public Pressure GetFirstOrDefault(Expression<Func<Pressure, bool>> filter)
        {
            IQueryable<Pressure> query = _db.Pressures;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Pressure entity)
        {
            _db.Pressures.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Pressure> entities)
        {
            _db.Pressures.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Pressure obj)
        {
            var ObjPressure = _db.Pressures.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjPressure != null)
            {
                ObjPressure.Name = obj.Name;
                ObjPressure.Description = obj.Description;
                ObjPressure.Price = obj.Price;
                ObjPressure.Memory = obj.Memory;
                ObjPressure.Speaker = obj.Speaker;
                if (ObjPressure.Image != null)
                {
                    ObjPressure.Image = obj.Image;
                }
                ObjPressure.BrandId = obj.BrandId;
                ObjPressure.CountryCategoryId = obj.CountryCategoryId;
                ObjPressure.PressureCategoryId = obj.PressureCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
