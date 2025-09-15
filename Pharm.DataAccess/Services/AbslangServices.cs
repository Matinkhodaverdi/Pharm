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
    public class AbslangServices : IAbslangServices
    {
        private readonly ApplicationDbContext _dbContext;

        public AbslangServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(AbslangVM entity)
        {
            _dbContext.Abslangs.Add(entity.Abslang);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Abslang> GetAll()
        {
            IEnumerable<Abslang> query = _dbContext.Abslangs.Include(x=>x.Brand).Include(x=>x.AbslangType).Include(x => x.CountryCategory);
            return query;
        }

        public Abslang GetFirstOrDefault(Expression<Func<Abslang, bool>> filter)
        {
            IQueryable<Abslang> query = _dbContext.Abslangs;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Abslang entity)
        {
            _dbContext.Abslangs.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Abslang obj)
        {
            var ObjAbslang = _dbContext.Abslangs.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjAbslang != null)
            {
                ObjAbslang.Price = obj.Price;
                ObjAbslang.Description = obj.Description;
                ObjAbslang.Name = obj.Name;
                ObjAbslang.Length = obj.Length;
                ObjAbslang.Width = obj.Width;
                if (ObjAbslang.Image != null)
                {
                    ObjAbslang.Image = obj.Image;
                }
                ObjAbslang.BrandId = obj.BrandId;
                ObjAbslang.AbslangTypeId = obj.AbslangTypeId;
                ObjAbslang.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
