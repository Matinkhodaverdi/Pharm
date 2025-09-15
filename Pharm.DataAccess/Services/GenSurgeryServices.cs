using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class GenSurgeryServices : IGenSurgeryServices
    {
        private readonly ApplicationDbContext _db;

        public GenSurgeryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(GenSurgeryVM entity)
        {
            _db.GenSurgeries.Add(entity.GenSurgery);
            _db.SaveChanges();
        }

        public IEnumerable<GenSurgery> GetAll()
        {
            IEnumerable<GenSurgery> query = _db.GenSurgeries.Include(x => x.Brand).Include(x => x.CountryCategory);
            return query;
        }

        public GenSurgery GetFirstOrDefault(Expression<Func<GenSurgery, bool>> filter)
        {
            IQueryable<GenSurgery> query = _db.GenSurgeries;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(GenSurgery entity)
        {
            _db.GenSurgeries.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<GenSurgery> entities)
        {
            _db.GenSurgeries.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(GenSurgery obj)
        {
            var ObjGenSurgery = _db.GenSurgeries.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjGenSurgery != null)
            {
                ObjGenSurgery.Name = obj.Name;
                ObjGenSurgery.Description = obj.Description;
                ObjGenSurgery.Price = obj.Price;
              
                ObjGenSurgery.Ability = obj.Ability;
                ObjGenSurgery.Size = obj.Size;
               
                if (ObjGenSurgery.Image != null)
                {
                    ObjGenSurgery.Image = obj.Image;
                }
                ObjGenSurgery.BrandId = obj.BrandId;
                ObjGenSurgery.CountryCategoryId = obj.CountryCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
