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
    public interface INasalTamponServices
    {
        public void Add(NasalTamponVM entity);
        public IEnumerable<NasalTampon> GetAll();
        public NasalTampon GetFirstOrDefault(Expression<Func<NasalTampon, bool>> filter);
        public void Remove(NasalTampon entity);
        public void Update(NasalTampon nasalTampon);
    }
}
