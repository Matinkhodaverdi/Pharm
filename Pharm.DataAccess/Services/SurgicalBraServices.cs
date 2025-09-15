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
    public class SurgicalBraServices : ISurgicalBraServices
    {
        private readonly ApplicationDbContext _dbContext;

        public SurgicalBraServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(SurgicalBraVM entity)
        {
            _dbContext.SurgicalBras.Add(entity.SurgicalBra);
            _dbContext.SaveChanges();
        }

        public IEnumerable<SurgicalBra> GetAll()
        {
            IEnumerable<SurgicalBra> query = _dbContext.SurgicalBras.Include(x => x.CountryCategory).Include(x=>x.Brand).Include(x=>x.SurgicalBraCategory)
                .Include(x => x.Color).Include(x => x.SizeCategory).Include(x => x.AroundTheChest);
            return query;
        }

        public SurgicalBra GetFirstOrDefault(Expression<Func<SurgicalBra, bool>> filter)
        {
            IQueryable<SurgicalBra> query = _dbContext.SurgicalBras;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(SurgicalBra entity)
        {
            _dbContext.SurgicalBras.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(SurgicalBra obj)
        {
            var ObjSurgicalBra = _dbContext.SurgicalBras.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjSurgicalBra != null)
            {
                ObjSurgicalBra.Name = obj.Name;
                ObjSurgicalBra.Price = obj.Price;
                ObjSurgicalBra.Description = obj.Description;
                ObjSurgicalBra.Ability = obj.Ability;
                ObjSurgicalBra.Ability = obj.Ability;
                if (ObjSurgicalBra.Image != null)
                {
                    ObjSurgicalBra.Image = obj.Image;
                }
                ObjSurgicalBra.BrandId = obj.BrandId;
                ObjSurgicalBra.SurgicalBraCategoryId = obj.SurgicalBraCategoryId;
                ObjSurgicalBra.ColorId = obj.ColorId;
                ObjSurgicalBra.SizeCategoryId = obj.SizeCategoryId;
                ObjSurgicalBra.AroundTheChestId = obj.AroundTheChestId;
                ObjSurgicalBra.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
