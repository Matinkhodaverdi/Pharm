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
    public class BedServices : IBedServices
    {
        private readonly ApplicationDbContext _dbContext;

        public BedServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(BedVM entity)
        {
            _dbContext.Beds.Add(entity.Bed);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Bed> GetAll()
        {
            IEnumerable<Bed> query = _dbContext.Beds.Include(x=>x.Brand).Include(x=>x.BedCategory).Include(x => x.CountryCategory);
            return query;
        }

        public Bed GetFirstOrDefault(Expression<Func<Bed, bool>> filter)
        {
            IQueryable<Bed> query = _dbContext.Beds;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Bed entity)
        {
            _dbContext.Beds.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Bed obj)
        {
            var ObjBed = _dbContext.Beds.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjBed != null)
            {
                ObjBed.Price = obj.Price;
                ObjBed.Description = obj.Description;
                ObjBed.Name = obj.Name;
                ObjBed.Ability = obj.Ability;
               
                if (ObjBed.Image != null)
                {
                    ObjBed.Image = obj.Image;
                }
                ObjBed.BrandId = obj.BrandId;
                ObjBed.BedCategoryId = obj.BedCategoryId;
                ObjBed.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
