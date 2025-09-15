using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class OxygenGeneratorServices : IOxygenGeneratorServices
    {
        private readonly ApplicationDbContext _db;

        public OxygenGeneratorServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(OxygenGeneratorVM entity)
        {
            _db.OxygenGenerators.Add(entity.OxygenGenerator);
            _db.SaveChanges();
        }

        public IEnumerable<OxygenGenerator> GetAll()
        {
            IEnumerable<OxygenGenerator> query = _db.OxygenGenerators.Include(x => x.CountryCategory).Include(x => x.OxygenGeneratorCategory).Include(x => x.Brand);
            return query;
        }

        public OxygenGenerator GetFirstOrDefault(Expression<Func<OxygenGenerator, bool>> filter)
        {
            IQueryable<OxygenGenerator> query = _db.OxygenGenerators;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OxygenGenerator entity)
        {
            _db.OxygenGenerators.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<OxygenGenerator> entities)
        {
            _db.OxygenGenerators.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(OxygenGenerator obj)
        {
            var ObjOxygenGenerator = _db.OxygenGenerators.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjOxygenGenerator != null)
            {
                ObjOxygenGenerator.Name = obj.Name;
                ObjOxygenGenerator.Description = obj.Description;
                ObjOxygenGenerator.Price = obj.Price;
                ObjOxygenGenerator.Warranty = obj.Warranty;
                if (ObjOxygenGenerator.Image != null)
                {
                    ObjOxygenGenerator.Image = obj.Image;
                }
                ObjOxygenGenerator.BrandId = obj.BrandId;
                ObjOxygenGenerator.CountryCategoryId = obj.CountryCategoryId;
                ObjOxygenGenerator.OxygenGeneratorCategoryId = obj.OxygenGeneratorCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
