using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class FumigationServices : IFumigationServices
    {
        private readonly ApplicationDbContext _db;

        public FumigationServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(FumigationVM entity)
        {
            _db.Fumigations.Add(entity.Fumigation);
            _db.SaveChanges();
        }

        public IEnumerable<Fumigation> GetAll()
        {
            IEnumerable<Fumigation> query = _db.Fumigations.Include(x => x.FumigationCategory).Include(x => x.CountryCategory).Include(x => x.Brand);
            return query;
        }

        public Fumigation GetFirstOrDefault(Expression<Func<Fumigation, bool>> filter)
        {
            IQueryable<Fumigation> query = _db.Fumigations;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Fumigation entity)
        {
            _db.Fumigations.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Fumigation> entities)
        {
            _db.Fumigations.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Fumigation obj)
        {
            var ObjFumigation = _db.Fumigations.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjFumigation != null)
            {
                ObjFumigation.Name = obj.Name;
                ObjFumigation.Description = obj.Description;
                ObjFumigation.Price = obj.Price;
                ObjFumigation.Timer = obj.Timer;
                ObjFumigation.Time = obj.Time;
               
                if (ObjFumigation.Image != null)
                {
                    ObjFumigation.Image = obj.Image;
                }
                ObjFumigation.BrandId = obj.BrandId;
                ObjFumigation.CountryCategoryId = obj.CountryCategoryId;
                ObjFumigation.FumigationCategoryId = obj.FumigationCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
