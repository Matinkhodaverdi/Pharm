using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class PhysiotherapyServices : IPhysiotherapyServices
    {
        private readonly ApplicationDbContext _db;

        public PhysiotherapyServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PhysiotherapyVM entity)
        {
            _db.Physiotherapies.Add(entity.Physiotherapy);
            _db.SaveChanges();
        }

        public IEnumerable<Physiotherapy> GetAll()
        {
            IEnumerable<Physiotherapy> query = _db.Physiotherapies.Include(x => x.CountryCategory).Include(x => x.PhysiotherapyCategory).Include(x => x.Brand);
            return query;
        }

        public Physiotherapy GetFirstOrDefault(Expression<Func<Physiotherapy, bool>> filter)
        {
            IQueryable<Physiotherapy> query = _db.Physiotherapies;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Physiotherapy entity)
        {
            _db.Physiotherapies.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<Physiotherapy> entities)
        {
            _db.Physiotherapies.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(Physiotherapy obj)
        {
            var ObjPhysiotherapy = _db.Physiotherapies.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjPhysiotherapy != null)
            {
                ObjPhysiotherapy.Name = obj.Name;
                ObjPhysiotherapy.Description = obj.Description;
                ObjPhysiotherapy.Price = obj.Price;
                ObjPhysiotherapy.Warranty = obj.Warranty;
                ObjPhysiotherapy.Ability  = obj.Ability;
                if (ObjPhysiotherapy.Image != null)
                {
                    ObjPhysiotherapy.Image = obj.Image;
                }
                ObjPhysiotherapy.BrandId = obj.BrandId;
                ObjPhysiotherapy.CountryCategoryId = obj.CountryCategoryId;
                ObjPhysiotherapy.PhysiotherapyCategoryId = obj.PhysiotherapyCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
