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
    public interface IHandSanitizerServices
    {
        public void Add(HandSanitizerVM entity);
        public IEnumerable<HandSanitizer> GetAll();
        public HandSanitizer GetFirstOrDefault(Expression<Func<HandSanitizer, bool>> filter);
        public void Remove(HandSanitizer entity);
        public void Update(HandSanitizer handSanitizer);
    }
}
