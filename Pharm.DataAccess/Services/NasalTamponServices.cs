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
    public class NasalTamponServices : INasalTamponServices
    {
        private readonly ApplicationDbContext _dbContext;

        public NasalTamponServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(NasalTamponVM entity)
        {
            _dbContext.NasalTampons.Add(entity.NasalTampon);
            _dbContext.SaveChanges();
        }

        public IEnumerable<NasalTampon> GetAll()
        {
            IEnumerable<NasalTampon> query = _dbContext.NasalTampons.Include(x=>x.Brand).Include(x => x.CountryCategory);
            return query;
        }

        public NasalTampon GetFirstOrDefault(Expression<Func<NasalTampon, bool>> filter)
        {
            IQueryable<NasalTampon> query = _dbContext.NasalTampons;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(NasalTampon entity)
        {
            _dbContext.NasalTampons.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(NasalTampon obj)
        {
            var ObjNasalTampon = _dbContext.NasalTampons.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjNasalTampon != null)
            {
                ObjNasalTampon.Price = obj.Price;
                ObjNasalTampon.Description = obj.Description;
                ObjNasalTampon.Name = obj.Name;
                ObjNasalTampon.Length = obj.Length;
                ObjNasalTampon.Width = obj.Width;
                ObjNasalTampon.Ability = obj.Ability;
                if (ObjNasalTampon.Image != null)
                {
                    ObjNasalTampon.Image = obj.Image;
                }
                ObjNasalTampon.BrandId = obj.BrandId;
                ObjNasalTampon.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
