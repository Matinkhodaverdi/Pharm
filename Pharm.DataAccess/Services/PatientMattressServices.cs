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
    public class PatientMattressServices : IPatientMattressServices
    {
        private readonly ApplicationDbContext _dbContext;

        public PatientMattressServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(PatientMattressVM entity)
        {
            _dbContext.PatientMattreses.Add(entity.PatientMattress);
            _dbContext.SaveChanges();
        }

        public IEnumerable<PatientMattress> GetAll()
        {
            IEnumerable<PatientMattress> query = _dbContext.PatientMattreses.Include(x=>x.Brand).Include(x => x.CountryCategory);
            return query;
        }

        public PatientMattress GetFirstOrDefault(Expression<Func<PatientMattress, bool>> filter)
        {
            IQueryable<PatientMattress> query = _dbContext.PatientMattreses;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(PatientMattress entity)
        {
            _dbContext.PatientMattreses.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(PatientMattress obj)
        {
            var ObjPatientMattress = _dbContext.PatientMattreses.FirstOrDefault(x => x.Id == obj.Id);
            if (ObjPatientMattress != null)
            {
                ObjPatientMattress.Price = obj.Price;
                ObjPatientMattress.Description = obj.Description;
                ObjPatientMattress.Name = obj.Name;
                ObjPatientMattress.Weight = obj.Weight;
                ObjPatientMattress.Dimensions = obj.Dimensions;
                if (ObjPatientMattress.Image != null)
                {
                    ObjPatientMattress.Image = obj.Image;
                }
                ObjPatientMattress.BrandId = obj.BrandId;
                ObjPatientMattress.CountryCategoryId = obj.CountryCategoryId;
            }
            _dbContext.SaveChanges();
        }
    }
}
