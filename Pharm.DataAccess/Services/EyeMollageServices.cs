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
    public class EyeMollageServices : IEyeMollageServices
    {
        private readonly ApplicationDbContext _dbContext;

        public EyeMollageServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(EyeMollageVM entity)
        {
            _dbContext.EyeMollages.Add(entity.EyeMollage);
            _dbContext.SaveChanges();
        }

        public IEnumerable<EyeMollage> GetAll()
        {
            IEnumerable<EyeMollage> query = _dbContext.EyeMollages.Include(x=>x.Brand).Include(x=>x.MollageCategory);
            return query;
        }

        public EyeMollage GetFirstOrDefault(Expression<Func<EyeMollage, bool>> filter)
        {
            IQueryable<EyeMollage> query = _dbContext.EyeMollages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(EyeMollage entity)
        {
            _dbContext.EyeMollages.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(EyeMollage obj)
        {
            var ObjEyeMollage = _dbContext.EyeMollages.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjEyeMollage != null)
            {

                ObjEyeMollage.Description = obj.Description;
                ObjEyeMollage.Name = obj.Name;
                ObjEyeMollage.Ability = obj.Ability;
                ObjEyeMollage.Price = obj.Price;
                if (ObjEyeMollage.Image != null)
                {
                    ObjEyeMollage.Image = obj.Image;
                }
                ObjEyeMollage.BrandId = obj.BrandId;
                ObjEyeMollage.MollageCategoryId = obj.MollageCategoryId;

            }
            _dbContext.SaveChanges();
        }
    }
}
