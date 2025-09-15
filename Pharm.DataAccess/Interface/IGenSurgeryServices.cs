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
    public interface IGenSurgeryServices
    {
        public void Add(GenSurgeryVM entity);
        IEnumerable<GenSurgery> GetAll();
        GenSurgery GetFirstOrDefault(Expression<Func<GenSurgery, bool>> filter);
        public void Remove(GenSurgery entity);
        public void RemoveRange(IEnumerable<GenSurgery> entities);
        public void Update(GenSurgery entity);
    }
}
