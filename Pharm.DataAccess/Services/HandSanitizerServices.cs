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
    public class HandSanitizerServices : IHandSanitizerServices
    {
        private readonly ApplicationDbContext _dbContext;

        public HandSanitizerServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(HandSanitizerVM entity)
        {
            _dbContext.HandSanitizers.Add(entity.HandSanitizer);
            _dbContext.SaveChanges();
        }

        public IEnumerable<HandSanitizer> GetAll()
        {
            IEnumerable<HandSanitizer> query = _dbContext.HandSanitizers.Include(x => x.TypeCategory).Include(x=>x.Brand).Include(x => x.CountryCategory).Include(x=>x.CountryCategory);
            return query;
        }

        public HandSanitizer GetFirstOrDefault(Expression<Func<HandSanitizer, bool>> filter)
        {
            IQueryable<HandSanitizer> query = _dbContext.HandSanitizers;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(HandSanitizer entity)
        {
            _dbContext.HandSanitizers.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(HandSanitizer obj)
        {
            var ObjHandSanitizer = _dbContext.HandSanitizers.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjHandSanitizer != null)
            {
                ObjHandSanitizer.Price = obj.Price;
                ObjHandSanitizer.Description = obj.Description;
                ObjHandSanitizer.Name = obj.Name;
                ObjHandSanitizer.Volume = obj.Volume;

                ObjHandSanitizer.SuitableFor = obj.SuitableFor;
                if (ObjHandSanitizer.Image != null)
                {
                    ObjHandSanitizer.Image = obj.Image;
                }
                ObjHandSanitizer.BrandId = obj.BrandId;
                ObjHandSanitizer.TypeCategoryId = obj.TypeCategoryId;
                ObjHandSanitizer.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
