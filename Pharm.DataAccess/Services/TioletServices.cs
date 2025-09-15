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
    public class TioletServices:ITioletServices
    {
        private readonly ApplicationDbContext _db;

        public TioletServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(TioletVM entity)
        {
            _db.Tiolets.Add(entity.Tiolet);
            _db.SaveChanges();
        }

        public IEnumerable<Tiolet> GetAll()
        {
            IEnumerable<Tiolet> query = _db.Tiolets.Include(x => x.CountryCategory).Include(i=> i.Brand).Include(i=> i.TioletCategory);
            return query;
        }

        public Tiolet GetFirstOrDefault(Expression<Func<Tiolet, bool>> filter)
        {
            IQueryable<Tiolet> query = _db.Tiolets;
            query = query.Where(filter);
            return query.FirstOrDefault();
         }

        public void Remove(Tiolet entity)
        {
            _db.Tiolets.Remove(entity);
            _db.SaveChanges();  
        }

        public void Update(Tiolet obj)
        {
            var ObjTiolet = _db.Tiolets.FirstOrDefault(x=> x.Id == obj.Id);
            if (ObjTiolet != null)
            {
                ObjTiolet.Description = obj.Description;
                ObjTiolet.Price = obj.Price;
                ObjTiolet.Ability = obj.Ability;
                ObjTiolet.Weight = obj.Weight;
                ObjTiolet.Name = obj.Name;
                if(ObjTiolet.Image != null)
                {
                    ObjTiolet.Image= obj.Image;
                }
                ObjTiolet.BrandId = obj.BrandId;
                ObjTiolet.CountryCategoryId = obj.CountryCategoryId;
                ObjTiolet.TioletCategoryId = obj.TioletCategoryId;

            }
            _db.SaveChanges();
        }
    }
}
