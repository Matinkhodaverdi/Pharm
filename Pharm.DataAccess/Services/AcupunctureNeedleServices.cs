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
    public class AcupunctureNeedleServices : IAcupunctureNeedleServices
    {
        private readonly ApplicationDbContext _dbContext;

        public AcupunctureNeedleServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(AcupunctureNeedleVM entity)
        {
            _dbContext.AcupunctureNeedles.Add(entity.AcupunctureNeedle);
            _dbContext.SaveChanges();
        }

        public IEnumerable<AcupunctureNeedle> GetAll()
        {
            IEnumerable<AcupunctureNeedle> query = _dbContext.AcupunctureNeedles.Include(x=>x.Brand).Include(x => x.CountryCategory);
            return query;
        }

        public AcupunctureNeedle GetFirstOrDefault(Expression<Func<AcupunctureNeedle, bool>> filter)
        {
            IQueryable<AcupunctureNeedle> query = _dbContext.AcupunctureNeedles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(AcupunctureNeedle entity)
        {
            _dbContext.AcupunctureNeedles.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(AcupunctureNeedle obj)
        {
            var ObjAcupunctureNeedle = _dbContext.AcupunctureNeedles.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjAcupunctureNeedle != null)
            {
                ObjAcupunctureNeedle.Price = obj.Price;
                ObjAcupunctureNeedle.Description = obj.Description;
                ObjAcupunctureNeedle.Name = obj.Name;
                ObjAcupunctureNeedle.Width = obj.Width;
                ObjAcupunctureNeedle.Gender = obj.Gender;
                if (ObjAcupunctureNeedle.Image != null)
                {
                    ObjAcupunctureNeedle.Image = obj.Image;
                }
                ObjAcupunctureNeedle.BrandId = obj.BrandId;
                ObjAcupunctureNeedle.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
