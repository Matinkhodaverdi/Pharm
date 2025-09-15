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
    public interface IGloveServices
    {
        public void Add(GloveVM entity);
        public IEnumerable<Glove> GetAll();
        public Glove GetFirstOrDefault(Expression<Func<Glove, bool>> filter);
        public void Remove(Glove entity);
        public void Update(Glove Glove);
    }
}
