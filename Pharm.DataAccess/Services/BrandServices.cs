using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services
{
    public class BrandServices : IBrandServices
    {
        private readonly ApplicationDbContext _db;

        public BrandServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(Brand entity)
        {
            _db.Brands.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<Brand> GetAll()
        {
            IEnumerable<Brand> query = _db.Brands;
            return query;
        }

        public Brand GetFirstOrDefault(Expression<Func<Brand, bool>> filter)
        {
            IQueryable<Brand> query = _db.Brands;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Brand entity)
        {
            _db.Brands.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(Brand brand)
        {
            _db.Brands.Update(brand);
            _db.SaveChanges();
        }
    }
}
