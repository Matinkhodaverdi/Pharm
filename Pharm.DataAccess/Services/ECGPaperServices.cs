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
    public class ECGPaperServices : IECGPaperServices
    {
        private readonly ApplicationDbContext _dbContext;

        public ECGPaperServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(ECGPaperVM entity)
        {
            _dbContext.ECGPapers.Add(entity.ECGPaper);
            _dbContext.SaveChanges();
        }

        public IEnumerable<ECGPaper> GetAll()
        {
            IEnumerable<ECGPaper> query = _dbContext.ECGPapers.Include(x => x.PaperChannel);
            return query;
        }

        public ECGPaper GetFirstOrDefault(Expression<Func<ECGPaper, bool>> filter)
        {
            IQueryable<ECGPaper> query = _dbContext.ECGPapers;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(ECGPaper entity)
        {
            _dbContext.ECGPapers.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(ECGPaper obj)
        {
            var ObjECGPaper = _dbContext.ECGPapers.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjECGPaper != null)
            {
              
                ObjECGPaper.Description = obj.Description;
                ObjECGPaper.Name = obj.Name;
                ObjECGPaper.Ability = obj.Ability;
                ObjECGPaper.Length = obj.Length;
                ObjECGPaper.Width = obj.Width;
                ObjECGPaper.Price = obj.Price;

                if(ObjECGPaper.Image != null)
                {
                    ObjECGPaper.Image = obj.Image;
                }
                ObjECGPaper.PaperChannelId = obj.PaperChannelId;
                ObjECGPaper.BrandId = obj.BrandId;
                ObjECGPaper.CountryCategoryId = obj.CountryCategoryId;
               
            }
            _dbContext.SaveChanges();
        }
    }
}
