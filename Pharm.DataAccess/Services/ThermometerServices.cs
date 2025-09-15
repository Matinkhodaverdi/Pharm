using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services

{
    public class ThermometerServices : IThermometerServices
    {
        private readonly ApplicationDbContext _db;

        public ThermometerServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ThermometerVM entity)
        {
            _db.Thermometers.Add(entity.Thermometer);
            _db.SaveChanges();
        }

        public IEnumerable<Thermometer> GetAll()
        {
            IEnumerable<Thermometer> query = _db.Thermometers.Include(x => x.CountryCategory).Include(x => x.ThermometerCategory).Include(x => x.Brand);
            return query;
        }

        public Thermometer GetFirstOrDefault(Expression<Func<Thermometer, bool>> filter)
        {
            IQueryable<Thermometer> query = _db.Thermometers;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Thermometer entity)
        {
            _db.Thermometers.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Thermometer> entities)
        {
            _db.Thermometers.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Thermometer obj)
        {
            var ObjThermometer = _db.Thermometers.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjThermometer != null)
            {
                ObjThermometer.Name = obj.Name;
                ObjThermometer.Description = obj.Description;
                ObjThermometer.Price = obj.Price;
                ObjThermometer.Domain = obj.Domain;
                ObjThermometer.Precision = obj.Precision;
                if (ObjThermometer.Image != null)
                {
                    ObjThermometer.Image = obj.Image;
                }
                ObjThermometer.BrandId = obj.BrandId;
                ObjThermometer.CountryCategoryId = obj.CountryCategoryId;
                ObjThermometer.ThermometerCategoryId = obj.ThermometerCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
