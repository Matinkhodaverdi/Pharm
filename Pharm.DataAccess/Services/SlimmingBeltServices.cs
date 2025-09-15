using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services
{
    public class SlimmingBeltServices:ISlimmingBeltServices
    {
        private readonly ApplicationDbContext _db;

        public SlimmingBeltServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(SlimmingBeltVM entity)
        {
           _db.SlimmingBelts.Add(entity.SlimmingBelt);
            _db.SaveChanges();
        }

        public IEnumerable<SlimmingBelt> GetAll()
        {
            IEnumerable<SlimmingBelt> query = _db.SlimmingBelts.Include(x => x.CountryCategory).Include(x=>x.SlimmingBeltCategory).Include(x => x.Brand);
            return query;
        }

        public SlimmingBelt GetFirstOrDefault(Expression<Func<SlimmingBelt, bool>> filter)
        {
            IQueryable<SlimmingBelt> query = _db.SlimmingBelts;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(SlimmingBelt entity)
        {
            _db.SlimmingBelts.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(SlimmingBelt obj)
        {
            var ObjSlimmingBelt = _db.SlimmingBelts.FirstOrDefault(x => x.Id == obj.Id);
            if(ObjSlimmingBelt != null)
            {
                ObjSlimmingBelt.Price = obj.Price;
                ObjSlimmingBelt.Ability = obj.Ability;
                ObjSlimmingBelt.Name = obj.Name;
               
                if(ObjSlimmingBelt.Image != null)
                {
                    ObjSlimmingBelt.Image = obj.Image;
                }
                ObjSlimmingBelt.BrandId = obj.BrandId;
                ObjSlimmingBelt.CountryCategoryId = obj.CountryCategoryId;
                ObjSlimmingBelt.SlimmingBeltCategoryId = obj.SlimmingBeltCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
