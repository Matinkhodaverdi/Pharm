using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class WheelchairServices : IWheelchairServices
    {
        private readonly ApplicationDbContext _db;

        public WheelchairServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(WheelchairVM entity)
        {
            _db.Wheelchairs.Add(entity.Wheelchair);
            _db.SaveChanges();
        }

        public IEnumerable<Wheelchair> GetAll()
        {
            IEnumerable<Wheelchair> query = _db.Wheelchairs.Include(x => x.CountryCategory).Include(x => x.CategoryWheelchair).Include(x => x.Brand);
            return query;
        }

        public Wheelchair GetFirstOrDefault(Expression<Func<Wheelchair, bool>> filter)
        {
            IQueryable<Wheelchair> query = _db.Wheelchairs;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Wheelchair entity)
        {
            _db.Wheelchairs.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Wheelchair> entities)
        {
            _db.Wheelchairs.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Wheelchair obj)
        {
            var ObjWheelchair = _db.Wheelchairs.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjWheelchair != null)
            {
                ObjWheelchair.Name = obj.Name;
                ObjWheelchair.Description = obj.Description;
                ObjWheelchair.Price = obj.Price;
                ObjWheelchair.Weight = obj.Weight;
                ObjWheelchair.MaxWeight = obj.MaxWeight;
                ObjWheelchair.Leg = obj.Leg;
                if (ObjWheelchair.Image != null)
                {
                    ObjWheelchair.Image = obj.Image;
                }
                ObjWheelchair.BrandId = obj.BrandId;
                ObjWheelchair.CountryCategoryId = obj.CountryCategoryId;
                ObjWheelchair.CategoryWheelchairId = obj.CategoryWheelchairId;
            }
            _db.SaveChanges();
        }
    }
}
