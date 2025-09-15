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
    public class NitrileServices : INitrileServices
    {
        private readonly ApplicationDbContext _dbContext;

        public NitrileServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(NitrileVM entity)
        {
            _dbContext.Nitriles.Add(entity.Nitrile);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Nitrile> GetAll()
        {
            IEnumerable<Nitrile> query = _dbContext.Nitriles.Include(x=>x.Brand).Include(x => x.CountryCategory).Include(x=>x.LatexCategory).Include(x => x.SizeCategory);
            return query;
        }

        public Nitrile GetFirstOrDefault(Expression<Func<Nitrile, bool>> filter)
        {
            IQueryable<Nitrile> query = _dbContext.Nitriles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Nitrile entity)
        {
            _dbContext.Nitriles.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Nitrile obj)
        {
            var ObjNitrile = _dbContext.Nitriles.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjNitrile != null)
            {
                ObjNitrile.Price = obj.Price;
                ObjNitrile.Description = obj.Description;
                ObjNitrile.Name = obj.Name;
                ObjNitrile.Ability = obj.Ability;
                ObjNitrile.Number = obj.Number;
               
                if (ObjNitrile.Image != null)
                {
                    ObjNitrile.Image = obj.Image;
                }
                ObjNitrile.BrandId = obj.BrandId;
                ObjNitrile.LatexCategoryId = obj.LatexCategoryId;
                ObjNitrile.SizeCategoryId = obj.SizeCategoryId;
                ObjNitrile.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
