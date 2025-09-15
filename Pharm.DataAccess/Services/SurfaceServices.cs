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
    public class SurfaceServices : ISurfaceServices
    {
        private readonly ApplicationDbContext _dbContext;

        public SurfaceServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(SurfaceVM entity)
        {
            _dbContext.Surfaces.Add(entity.Surface);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Surface> GetAll()
        {
            IEnumerable<Surface> query = _dbContext.Surfaces.Include(x => x.TypeCategory).Include(x=>x.Brand).Include(x => x.CountryCategory).Include(x=>x.CountryCategory);
            return query;
        }

        public Surface GetFirstOrDefault(Expression<Func<Surface, bool>> filter)
        {
            IQueryable<Surface> query = _dbContext.Surfaces;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Surface entity)
        {
            _dbContext.Surfaces.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Surface obj)
        {
            var ObjSurface = _dbContext.Surfaces.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjSurface != null)
            {
                ObjSurface.Price = obj.Price;
                ObjSurface.Description = obj.Description;
                ObjSurface.Name = obj.Name;
                ObjSurface.Volume = obj.Volume;

                ObjSurface.SuitableFor = obj.SuitableFor;
                if (ObjSurface.Image != null)
                {
                    ObjSurface.Image = obj.Image;
                }
                ObjSurface.BrandId = obj.BrandId;
                ObjSurface.TypeCategoryId = obj.TypeCategoryId;
                ObjSurface.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
