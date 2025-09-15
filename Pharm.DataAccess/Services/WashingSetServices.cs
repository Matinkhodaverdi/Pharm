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
    public class WashingSetServices : IWashingSetServices
    {
        private readonly ApplicationDbContext _dbContext;

        public WashingSetServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(WashingSetVM entity)
        {
            _dbContext.WashingSets.Add(entity.WashingSet);
            _dbContext.SaveChanges();
        }

        public IEnumerable<WashingSet> GetAll()
        {
            IEnumerable<WashingSet> query = _dbContext.WashingSets.Include(x=>x.Brand).Include(x=>x.CountryCategory).Include(x => x.NumberCategory);
            return query;
        }

        public WashingSet GetFirstOrDefault(Expression<Func<WashingSet, bool>> filter)
        {
            IQueryable<WashingSet> query = _dbContext.WashingSets;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(WashingSet entity)
        {
            _dbContext.WashingSets.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(WashingSet obj)
        {
            var ObjWashingSet = _dbContext.WashingSets.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjWashingSet != null)
            {
                ObjWashingSet.Price = obj.Price;
                ObjWashingSet.Description = obj.Description;
                ObjWashingSet.Name = obj.Name;
                ObjWashingSet.Guide = obj.Guide;
                if (ObjWashingSet.Image != null)
                {
                    ObjWashingSet.Image = obj.Image;
                }
                ObjWashingSet.BrandId = obj.BrandId;
                ObjWashingSet.NumberCategoryId = obj.NumberCategoryId;
                ObjWashingSet.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
