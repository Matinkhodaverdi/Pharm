using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class MassageServices : IMassageServices
    {
        private readonly ApplicationDbContext _db;

        public MassageServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(MassageVM entity)
        {
            _db.Massages.Add(entity.Massage);
            _db.SaveChanges();
        }

        public IEnumerable<Massage> GetAll()
        {
            IEnumerable<Massage> query = _db.Massages.Include(x => x.MassageCategory).Include(x => x.CountryCategory).Include(x => x.Brand);
            return query;
        }

        public Massage GetFirstOrDefault(Expression<Func<Massage, bool>> filter)
        {
            IQueryable<Massage> query = _db.Massages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Massage entity)
        {
            _db.Massages.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Massage> entities)
        {
            _db.Massages.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Massage obj)
        {
            var ObjMassage = _db.Massages.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjMassage != null)
            {
                ObjMassage.Name = obj.Name;
                ObjMassage.Description = obj.Description;
                ObjMassage.Price = obj.Price;
               
                ObjMassage.Control = obj.Control;
                if (ObjMassage.Image != null)
                {
                    ObjMassage.Image = obj.Image;
                }
                ObjMassage.BrandId = obj.BrandId;
                ObjMassage.CountryCategoryId = obj.CountryCategoryId;
                ObjMassage.MassageCategoryId = obj.MassageCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
