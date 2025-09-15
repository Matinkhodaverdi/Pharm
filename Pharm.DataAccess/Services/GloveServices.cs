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
    public class GloveServices : IGloveServices
    {
        private readonly ApplicationDbContext _dbContext;

        public GloveServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(GloveVM entity)
        {
            _dbContext.Gloves.Add(entity.Glove);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Glove> GetAll()
        {
            IEnumerable<Glove> query = _dbContext.Gloves.Include(x=>x.Brand).Include(x => x.CountryCategory).Include(x=>x.GlovesSize);
            return query;
        }

        public Glove GetFirstOrDefault(Expression<Func<Glove, bool>> filter)
        {
            IQueryable<Glove> query = _dbContext.Gloves;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Glove entity)
        {
            _dbContext.Gloves.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Glove obj)
        {
            var ObjGlove = _dbContext.Gloves.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjGlove != null)
            {
                ObjGlove.Price = obj.Price;
                ObjGlove.Description = obj.Description;
                ObjGlove.Name = obj.Name;
                ObjGlove.Ability = obj.Ability;
                if (ObjGlove.Image != null)
                {
                    ObjGlove.Image = obj.Image;
                }
                ObjGlove.BrandId = obj.BrandId;
                ObjGlove.CountryCategoryId = obj.CountryCategoryId;
                ObjGlove.GlovesSizeId = obj.GlovesSizeId;
            }
            _dbContext.SaveChanges();
        }
    }
}
