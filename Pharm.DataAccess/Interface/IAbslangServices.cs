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
    public interface IAbslangServices
    {
        public void Add(AbslangVM entity);
        public IEnumerable<Abslang> GetAll();
        public Abslang GetFirstOrDefault(Expression<Func<Abslang, bool>> filter);
        public void Remove(Abslang entity);
        public void Update(Abslang Abslang);
    }
}
