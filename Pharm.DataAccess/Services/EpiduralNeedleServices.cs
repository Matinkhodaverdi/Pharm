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
    public class EpiduralNeedleServices : IEpiduralNeedleServices
    {
        private readonly ApplicationDbContext _dbContext;

        public EpiduralNeedleServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(EpiduralNeedleVM entity)
        {
            _dbContext.EpiduralNeedles.Add(entity.EpiduralNeedle);
            _dbContext.SaveChanges();
        }

        public IEnumerable<EpiduralNeedle> GetAll()
        {
            IEnumerable<EpiduralNeedle> query = _dbContext.EpiduralNeedles.Include(x=>x.Brand).Include(x=>x.EpiduralNeedleSize).Include(x => x.CountryCategory);
            return query;
        }

        public EpiduralNeedle GetFirstOrDefault(Expression<Func<EpiduralNeedle, bool>> filter)
        {
            IQueryable<EpiduralNeedle> query = _dbContext.EpiduralNeedles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(EpiduralNeedle entity)
        {
            _dbContext.EpiduralNeedles.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(EpiduralNeedle obj)
        {
            var ObjEpiduralNeedle = _dbContext.EpiduralNeedles.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjEpiduralNeedle != null)
            {
                ObjEpiduralNeedle.Price = obj.Price;
                ObjEpiduralNeedle.Description = obj.Description;
                ObjEpiduralNeedle.Name = obj.Name;
                ObjEpiduralNeedle.Ability = obj.Ability;
                if (ObjEpiduralNeedle.Image != null)
                {
                    ObjEpiduralNeedle.Image = obj.Image;
                }
                ObjEpiduralNeedle.BrandId = obj.BrandId;
                ObjEpiduralNeedle.EpiduralNeedleSizeId = obj.EpiduralNeedleSizeId;
                ObjEpiduralNeedle.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
