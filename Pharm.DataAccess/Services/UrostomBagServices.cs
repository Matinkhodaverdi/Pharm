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
    public class UrostomBagServices : IUrostomBagServices
    {
        private readonly ApplicationDbContext _dbContext;

        public UrostomBagServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(UrostomBagVM entity)
        {
            _dbContext.UrostomBags.Add(entity.UrostomBag);
            _dbContext.SaveChanges();
        }

        public IEnumerable<UrostomBag> GetAll()
        {
            IEnumerable<UrostomBag> query = _dbContext.UrostomBags.Include(x => x.CountryCategory).Include(x=>x.Brand).Include(x=>x.UrostomBagCategory)
                .Include(x => x.Color).Include(x => x.UrostomBagSize);
            return query;
        }

        public UrostomBag GetFirstOrDefault(Expression<Func<UrostomBag, bool>> filter)
        {
            IQueryable<UrostomBag> query = _dbContext.UrostomBags;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(UrostomBag entity)
        {
            _dbContext.UrostomBags.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(UrostomBag obj)
        {
            var ObjUrostomBag = _dbContext.UrostomBags.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjUrostomBag != null)
            {
                ObjUrostomBag.Price = obj.Price;
                ObjUrostomBag.Description = obj.Description;
                ObjUrostomBag.Name = obj.Name;
                ObjUrostomBag.Number = obj.Number; 
               
                if (ObjUrostomBag.Image != null)
                {
                    ObjUrostomBag.Image = obj.Image;
                }
                ObjUrostomBag.BrandId = obj.BrandId;
                ObjUrostomBag.UrostomBagCategoryId = obj.UrostomBagCategoryId;
                ObjUrostomBag.ColorId = obj.ColorId;
                ObjUrostomBag.UrostomBagSizeId = obj.UrostomBagSizeId;
                ObjUrostomBag.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
