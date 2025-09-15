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
    public class DentalMollageServices : IDentalMollageServices
    {
        private readonly ApplicationDbContext _dbContext;

        public DentalMollageServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(DentalMollageVM entity)
        {
            _dbContext.DentalMollages.Add(entity.DentalMollage);
            _dbContext.SaveChanges();
        }

        public IEnumerable<DentalMollage> GetAll()
        {
            IEnumerable<DentalMollage> query = _dbContext.DentalMollages.Include(x=>x.Brand).Include(x=>x.MollageCategory);
            return query;
        }

        public DentalMollage GetFirstOrDefault(Expression<Func<DentalMollage, bool>> filter)
        {
            IQueryable<DentalMollage> query = _dbContext.DentalMollages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(DentalMollage entity)
        {
            _dbContext.DentalMollages.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(DentalMollage obj)
        {
            var ObjDentalMollage = _dbContext.DentalMollages.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjDentalMollage != null)
            {

                ObjDentalMollage.Description = obj.Description;
                ObjDentalMollage.Name = obj.Name;
                ObjDentalMollage.Ability = obj.Ability;
                ObjDentalMollage.Price = obj.Price;
                if (ObjDentalMollage.Image != null)
                {
                    ObjDentalMollage.Image = obj.Image;
                }
                ObjDentalMollage.BrandId = obj.BrandId;
                ObjDentalMollage.MollageCategoryId = obj.MollageCategoryId;

            }
            _dbContext.SaveChanges();
        }
    }
}
