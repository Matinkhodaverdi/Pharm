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
    public class MuscleMollageServices : IMuscleMollageServices
    {
        private readonly ApplicationDbContext _dbContext;

        public MuscleMollageServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(MuscleMollageVM entity)
        {
            _dbContext.MuscleMollages.Add(entity.MuscleMollage);
            _dbContext.SaveChanges();
        }

        public IEnumerable<MuscleMollage> GetAll()
        {
            IEnumerable<MuscleMollage> query = _dbContext.MuscleMollages.Include(x=>x.Brand).Include(x=>x.MollageCategory);
            return query;
        }

        public MuscleMollage GetFirstOrDefault(Expression<Func<MuscleMollage, bool>> filter)
        {
            IQueryable<MuscleMollage> query = _dbContext.MuscleMollages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(MuscleMollage entity)
        {
            _dbContext.MuscleMollages.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(MuscleMollage obj)
        {
            var ObjMuscleMollage = _dbContext.MuscleMollages.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjMuscleMollage != null)
            {
                ObjMuscleMollage.Description = obj.Description;
                ObjMuscleMollage.Name = obj.Name;
                ObjMuscleMollage.Ability = obj.Ability;
                ObjMuscleMollage.Price = obj.Price;
                ObjMuscleMollage.Guide = obj.Guide;
                if (ObjMuscleMollage.Image != null)
                {
                    ObjMuscleMollage.Image = obj.Image;
                }
                ObjMuscleMollage.BrandId = obj.BrandId;
                ObjMuscleMollage.MollageCategoryId = obj.MollageCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
