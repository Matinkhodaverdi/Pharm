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
    public interface IUrostomBagServices
    {
        public void Add(UrostomBagVM entity);
        public IEnumerable<UrostomBag> GetAll();
        public UrostomBag GetFirstOrDefault(Expression<Func<UrostomBag, bool>> filter);
        public void Remove(UrostomBag entity);
        public void Update(UrostomBag urostomBag);
    }
}
