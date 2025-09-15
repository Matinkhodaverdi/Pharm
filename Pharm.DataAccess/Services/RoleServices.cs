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
    public class RoleServices : IRoleServices
    {
        private readonly ApplicationDbContext _dbContext;

        public RoleServices(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(Role entity)
        {
            _dbContext.Roles.Add(entity);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Role> GetAll()
        {
            IEnumerable<Role> query = _dbContext.Roles;
            return query;
        }

        public Role GetFirstOrDefault(Expression<Func<Role, bool>> filter)
        {
            IQueryable<Role> query = _dbContext.Roles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(Role entity)
        {
            _dbContext.Roles.Remove(entity);
            _dbContext.SaveChanges();
        }

        public void Update(Role role)
        {

            _dbContext.Roles.Update(role);
            _dbContext.SaveChanges();
        }
    }
}
