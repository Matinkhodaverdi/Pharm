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
    public class MollageBreathingServices : IMollageBreathingServices
    {
        private readonly ApplicationDbContext _dbContext;

        public MollageBreathingServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(MollageBreathingVM entity)
        {
            _dbContext.MollageBreathings.Add(entity.MollageBreathing);
            _dbContext.SaveChanges();
        }

        public IEnumerable<MollageBreathing> GetAll()
        {
            IEnumerable<MollageBreathing> query = _dbContext.MollageBreathings.Include(x=>x.Brand).Include(x=>x.MollageCategory);
            return query;
        }

        public MollageBreathing GetFirstOrDefault(Expression<Func<MollageBreathing, bool>> filter)
        {
            IQueryable<MollageBreathing> query = _dbContext.MollageBreathings;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(MollageBreathing entity)
        {
            _dbContext.MollageBreathings.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(MollageBreathing obj)
        {
            var ObjMollageBreathing = _dbContext.MollageBreathings.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjMollageBreathing != null)
            {

                ObjMollageBreathing.Description = obj.Description;
                ObjMollageBreathing.Name = obj.Name;
                ObjMollageBreathing.Ability = obj.Ability;
                ObjMollageBreathing.Price = obj.Price;
                if (ObjMollageBreathing.Image != null)
                {
                    ObjMollageBreathing.Image = obj.Image;
                }
                ObjMollageBreathing.BrandId = obj.BrandId;
                ObjMollageBreathing.MollageCategoryId = obj.MollageCategoryId;

            }
            _dbContext.SaveChanges();
        }
    }
}
