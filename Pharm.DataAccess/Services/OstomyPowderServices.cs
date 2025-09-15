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
    public class OstomyPowderServices : IOstomyPowderServices
    {
        private readonly ApplicationDbContext _dbContext;

        public OstomyPowderServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(OstomyPowderVM entity)
        {
            _dbContext.OstomyPowders.Add(entity.OstomyPowder);
            _dbContext.SaveChanges();
        }

        public IEnumerable<OstomyPowder> GetAll()
        {
            IEnumerable<OstomyPowder> query = _dbContext.OstomyPowders.Include(x => x.CountryCategory).Include(x=>x.Brand).Include(x=>x.OstomyPowderSize);
            return query;
        }

        public OstomyPowder GetFirstOrDefault(Expression<Func<OstomyPowder, bool>> filter)
        {
            IQueryable<OstomyPowder> query = _dbContext.OstomyPowders;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OstomyPowder entity)
        {
            _dbContext.OstomyPowders.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(OstomyPowder obj)
        {
            var ObjOstomyPowder = _dbContext.OstomyPowders.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjOstomyPowder != null)
            {
                ObjOstomyPowder.Price = obj.Price;
                ObjOstomyPowder.Description = obj.Description;
                ObjOstomyPowder.Name = obj.Name;
                ObjOstomyPowder.Number = obj.Number;
                if (ObjOstomyPowder.Image != null)
                {
                    ObjOstomyPowder.Image = obj.Image;
                }
                ObjOstomyPowder.BrandId = obj.BrandId;
                ObjOstomyPowder.CountryCategoryId = obj.CountryCategoryId;
                ObjOstomyPowder.OstomyPowderSizeId = obj.OstomyPowderSizeId;
            }
            _dbContext.SaveChanges();
        }
    }
}
