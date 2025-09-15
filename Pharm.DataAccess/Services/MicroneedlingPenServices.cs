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
    public class MicroneedlingPenServices : IMicroneedlingPenServices
    {
        private readonly ApplicationDbContext _db;

        public MicroneedlingPenServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(MicroneedlingPenVM entity)
        {
            _db.MicroneedlingPens.Add(entity.MicroneedlingPen);
            _db.SaveChanges();
        }

        public IEnumerable<MicroneedlingPen> GetAll()
        {
            IEnumerable<MicroneedlingPen> query = _db.MicroneedlingPens.Include(x=>x.Brand).Include(x => x.CountryCategory);
            return query;
        }

        public MicroneedlingPen GetFirstOrDefault(Expression<Func<MicroneedlingPen, bool>> filter)
        {
            IQueryable<MicroneedlingPen> query = _db.MicroneedlingPens;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(MicroneedlingPen entity)
        {
            _db.MicroneedlingPens.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(MicroneedlingPen obj)
        {
            var ObjMicroneedlingPen = _db.MicroneedlingPens.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjMicroneedlingPen != null)
            {
                ObjMicroneedlingPen.Price = obj.Price;
                ObjMicroneedlingPen.Ability = obj.Ability;
                ObjMicroneedlingPen.Description = obj.Description;
                ObjMicroneedlingPen.Name = obj.Name;
                if (ObjMicroneedlingPen.Image != null)
                {
                    ObjMicroneedlingPen.Image = obj.Image;
                }
                ObjMicroneedlingPen.BrandId = obj.BrandId;
                ObjMicroneedlingPen.CountryCategoryId = obj.CountryCategoryId;
            }
            _db.SaveChanges();
        }
    }
}
