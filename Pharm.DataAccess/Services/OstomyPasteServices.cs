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
    public class OstomyPasteServices : IOstomyPasteServices
    {
        private readonly ApplicationDbContext _dbContext;

        public OstomyPasteServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(OstomyPasteVM entity)
        {
            _dbContext.OstomyPastes.Add(entity.OstomyPaste);
            _dbContext.SaveChanges();
        }

        public IEnumerable<OstomyPaste> GetAll()
        {
            IEnumerable<OstomyPaste> query = _dbContext.OstomyPastes.Include(x => x.CountryCategory).Include(x=>x.Brand).Include(x=>x.OstomyPasteCategory);
            return query;
        }

        public OstomyPaste GetFirstOrDefault(Expression<Func<OstomyPaste, bool>> filter)
        {
            IQueryable<OstomyPaste> query = _dbContext.OstomyPastes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OstomyPaste entity)
        {
            _dbContext.OstomyPastes.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(OstomyPaste obj)
        {
            var ObjOstomyPaste = _dbContext.OstomyPastes.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjOstomyPaste != null)
            {
                ObjOstomyPaste.Price = obj.Price;
                ObjOstomyPaste.Description = obj.Description;
                ObjOstomyPaste.Name = obj.Name;
                ObjOstomyPaste.Weigth = obj.Weigth;
                if (ObjOstomyPaste.Image != null)
                {
                    ObjOstomyPaste.Image = obj.Image;
                }
                ObjOstomyPaste.BrandId = obj.BrandId;
                ObjOstomyPaste.CountryCategoryId = obj.CountryCategoryId;
                ObjOstomyPaste.OstomyPasteCategoryId = obj.OstomyPasteCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
