using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class TrolleyServices : ITrolleyServices
    {
        private readonly ApplicationDbContext _db;

        public TrolleyServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(TrolleyVM entity)
        {
            _db.Trolleys.Add(entity.Trolley);
            _db.SaveChanges();
        }

        public IEnumerable<Trolley> GetAll()
        {
            IEnumerable<Trolley> query = _db.Trolleys.Include(x => x.CountryCategory).Include(x => x.TrolleyCategory).Include(x => x.Brand).Include(x=> x.ModelCategory)
                .Include(x => x.SizeCategory);
            return query;
        }

        public Trolley GetFirstOrDefault(Expression<Func<Trolley, bool>> filter)
        {
            IQueryable<Trolley> query = _db.Trolleys;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Trolley entity)
        {
            _db.Trolleys.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Trolley> entities)
        {
            _db.Trolleys.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Trolley obj)
        {
            var ObjTrolley = _db.Trolleys.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjTrolley != null)
            {
                ObjTrolley.Name = obj.Name;
                ObjTrolley.Description = obj.Description;
                ObjTrolley.Price = obj.Price;
               
                if (ObjTrolley.Image != null)
                {
                    ObjTrolley.Image = obj.Image;
                }
                ObjTrolley.BrandId = obj.BrandId;
                ObjTrolley.TrolleyCategoryId = obj.TrolleyCategoryId;
                ObjTrolley.SizeCategoryId = obj.SizeCategoryId;
                ObjTrolley.ModelCategoryId = obj.ModelCategoryId;
                ObjTrolley.CountryCategoryId = obj.CountryCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
