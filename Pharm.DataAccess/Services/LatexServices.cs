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
    public class LatexServices : ILatexServices
    {
        private readonly ApplicationDbContext _dbContext;

        public LatexServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(LatexVM entity)
        {
            _dbContext.Latexes.Add(entity.Latex);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Latex> GetAll()
        {
            IEnumerable<Latex> query = _dbContext.Latexes.Include(x=>x.Brand).Include(x => x.CountryCategory).Include(x=>x.LatexCategory).Include(x => x.SizeCategory);
            return query;
        }

        public Latex GetFirstOrDefault(Expression<Func<Latex, bool>> filter)
        {
            IQueryable<Latex> query = _dbContext.Latexes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Latex entity)
        {
            _dbContext.Latexes.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Latex obj)
        {
            var ObjLatex = _dbContext.Latexes.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjLatex != null)
            {
                ObjLatex.Price = obj.Price;
                ObjLatex.Description = obj.Description;
                ObjLatex.Name = obj.Name;
                ObjLatex.Ability = obj.Ability;               
                ObjLatex.Number = obj.Number;
                if (ObjLatex.Image != null)
                {
                    ObjLatex.Image = obj.Image;
                }
                ObjLatex.BrandId = obj.BrandId;
                ObjLatex.LatexCategoryId = obj.LatexCategoryId;
                ObjLatex.SizeCategoryId = obj.SizeCategoryId;
                ObjLatex.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
