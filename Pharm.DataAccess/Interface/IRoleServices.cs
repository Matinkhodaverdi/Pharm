using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface
{
    public interface IRoleServices
    {
        public void Add(Role entity);
        public IEnumerable<Role> GetAll();
        public Role GetFirstOrDefault(Expression<Func<Role, bool>> filter);
        public void Remove(Role entity);
        public void Update(Role role);
    }
}
