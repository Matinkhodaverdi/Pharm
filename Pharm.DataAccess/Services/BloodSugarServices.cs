using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class BloodSugarServices : IBloodSugarServices
    {
        private readonly ApplicationDbContext _db;

        public BloodSugarServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(BloodSugarVM entity)
        {
            _db.BloodSugars.Add(entity.BloodSugar);
            _db.SaveChanges();
        }

        public IEnumerable<BloodSugar> GetAll()
        {
            IEnumerable<BloodSugar> query = _db.BloodSugars.Include(x => x.BloodSugarCategory).Include(x => x.CountryCategory).Include(x => x.Brand);
            return query;
        }

        public BloodSugar GetFirstOrDefault(Expression<Func<BloodSugar, bool>> filter)
        {
            IQueryable<BloodSugar> query = _db.BloodSugars;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(BloodSugar entity)
        {
            _db.BloodSugars.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<BloodSugar> entities)
        {
            _db.BloodSugars.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(BloodSugar obj)
        {
            var ObjBloodSugar = _db.BloodSugars.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjBloodSugar != null)
            {
                ObjBloodSugar.Name = obj.Name;
                ObjBloodSugar.Description = obj.Description;
                ObjBloodSugar.Price = obj.Price;
              
                ObjBloodSugar.Specs = obj.Specs;
                if (ObjBloodSugar.Image != null)
                {
                    ObjBloodSugar.Image = obj.Image;
                }
                ObjBloodSugar.BrandId = obj.BrandId;
                ObjBloodSugar.CountryCategoryId = obj.CountryCategoryId;
                ObjBloodSugar.BloodSugarCategoryId = obj.BloodSugarCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
