using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class LiftServices : ILiftServices
    {
        private readonly ApplicationDbContext _db;

        public LiftServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(LiftVM entity)
        {
            _db.Lifts.Add(entity.Lift);
            _db.SaveChanges();
        }

        public IEnumerable<Lift> GetAll()
        {
            IEnumerable<Lift> query = _db.Lifts.Include(x => x.LiftCategory).Include(x => x.CountryCategory).Include(x => x.Brand);
            return query;
        }

        public Lift GetFirstOrDefault(Expression<Func<Lift, bool>> filter)
        {
            IQueryable<Lift> query = _db.Lifts;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Lift entity)
        {
            _db.Lifts.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Lift> entities)
        {
            _db.Lifts.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Lift obj)
        {
            var ObjLift = _db.Lifts.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjLift != null)
            {
                ObjLift.Name = obj.Name;
                ObjLift.Description = obj.Description;
                ObjLift.Price = obj.Price;
                ObjLift.Weigth = obj.Weigth;
                ObjLift.MaxWeigth = obj.MaxWeigth;
                ObjLift.Control = obj.Control;
                if (ObjLift.Image != null)
                {
                    ObjLift.Image = obj.Image;
                }
                ObjLift.BrandId = obj.BrandId;
                ObjLift.CountryCategoryId = obj.CountryCategoryId;
                ObjLift.LiftCategoryId = obj.LiftCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
