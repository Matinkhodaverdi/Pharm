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
    public interface ISurgicalBraServices
    {
        public void Add(SurgicalBraVM entity);
        public IEnumerable<SurgicalBra> GetAll();
        public SurgicalBra GetFirstOrDefault(Expression<Func<SurgicalBra, bool>> filter);
        public void Remove(SurgicalBra entity);
        public void Update(SurgicalBra SurgicalBra);
    }
}
