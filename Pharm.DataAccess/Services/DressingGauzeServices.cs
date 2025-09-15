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
    public class DressingGauzeServices : IDressingGauzeServices
    {
        private readonly ApplicationDbContext _dbContext;

        public DressingGauzeServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(DressingGauzeVM entity)
        {
            _dbContext.DressingGauzes.Add(entity.DressingGauze);
            _dbContext.SaveChanges();
        }

        public IEnumerable<DressingGauze> GetAll()
        {
            IEnumerable<DressingGauze> query = _dbContext.DressingGauzes.Include(x=>x.Brand).Include(x => x.CountryCategory);
            return query;
        }

        public DressingGauze GetFirstOrDefault(Expression<Func<DressingGauze, bool>> filter)
        {
            IQueryable<DressingGauze> query = _dbContext.DressingGauzes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(DressingGauze entity)
        {
            _dbContext.DressingGauzes.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(DressingGauze obj)
        {
            var ObjDressingGauze = _dbContext.DressingGauzes.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjDressingGauze != null)
            {
                ObjDressingGauze.Price = obj.Price;
                ObjDressingGauze.Description = obj.Description;
                ObjDressingGauze.Name = obj.Name;
                ObjDressingGauze.Ability = obj.Ability;
                if (ObjDressingGauze.Image != null)
                {
                    ObjDressingGauze.Image = obj.Image;
                }
                ObjDressingGauze.BrandId = obj.BrandId;
                ObjDressingGauze.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
