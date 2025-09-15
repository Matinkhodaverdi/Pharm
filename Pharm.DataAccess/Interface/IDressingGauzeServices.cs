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
    public interface IDressingGauzeServices
    {
        public void Add(DressingGauzeVM entity);
        public IEnumerable<DressingGauze> GetAll();
        public DressingGauze GetFirstOrDefault(Expression<Func<DressingGauze, bool>> filter);
        public void Remove(DressingGauze entity);
        public void Update(DressingGauze dressingGauze);
    }
}
