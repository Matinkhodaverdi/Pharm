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
    public class SutureThreadServices : ISutureThreadServices
    {
        private readonly ApplicationDbContext _dbContext;

        public SutureThreadServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(SutureThreadVM entity)
        {
            _dbContext.SutureThreads.Add(entity.SutureThread);
            _dbContext.SaveChanges();
        }

        public IEnumerable<SutureThread> GetAll()
        {
            IEnumerable<SutureThread> query = _dbContext.SutureThreads.Include(x => x.CountryCategory).Include(x=>x.Brand).Include(x=>x.Color);
            return query;
        }

        public SutureThread GetFirstOrDefault(Expression<Func<SutureThread, bool>> filter)
        {
            IQueryable<SutureThread> query = _dbContext.SutureThreads;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(SutureThread entity)
        {
            _dbContext.SutureThreads.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(SutureThread obj)
        {
            var ObjSutureThread = _dbContext.SutureThreads.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjSutureThread != null)
            {
                ObjSutureThread.Price = obj.Price;
                ObjSutureThread.Description = obj.Description;
                ObjSutureThread.Name = obj.Name;
                ObjSutureThread.Ability = obj.Ability;
                ObjSutureThread.Gender = obj.Gender;
                if (ObjSutureThread.Image != null)
                {
                    ObjSutureThread.Image = obj.Image;
                }
                ObjSutureThread.BrandId = obj.BrandId;
                ObjSutureThread.CountryCategoryId = obj.CountryCategoryId;
                ObjSutureThread.ColorId = obj.ColorId;
            }
            _dbContext.SaveChanges();
        }
    }
}
