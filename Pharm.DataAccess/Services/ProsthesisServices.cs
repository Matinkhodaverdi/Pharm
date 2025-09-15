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
    public class ProsthesisServices : IProsthesisServices
    {
        private readonly ApplicationDbContext _dbContext;

        public ProsthesisServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(ProsthesisVM entity)
        {
            _dbContext.Prostheses.Add(entity.Prosthesis);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Prosthesis> GetAll()
        {
            IEnumerable<Prosthesis> query = _dbContext.Prostheses.Include(x => x.CountryCategory).Include(x => x.Brand).Include(x => x.ProsthesisCategory);
            return query;
        }

        public Prosthesis GetFirstOrDefault(Expression<Func<Prosthesis, bool>> filter)
        {
            IQueryable<Prosthesis> query = _dbContext.Prostheses;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Prosthesis entity)
        {
            _dbContext.Prostheses.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Prosthesis obj)
        {
            var ObjProsthesis = _dbContext.Prostheses.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjProsthesis != null)
            {
                ObjProsthesis.Price = obj.Price;
                ObjProsthesis.Description = obj.Description;
                ObjProsthesis.Name = obj.Name;
                ObjProsthesis.OverallSize = obj.OverallSize;
                ObjProsthesis.Size = obj.Size;
                ObjProsthesis.UnderbustSize = obj.UnderbustSize;
                if (ObjProsthesis.Image != null)
                {
                    ObjProsthesis.Image = obj.Image;
                }
                ObjProsthesis.BrandId = obj.BrandId;
                ObjProsthesis.CountryCategoryId = obj.CountryCategoryId;
                ObjProsthesis.ProsthesisCategoryId = obj.ProsthesisCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
