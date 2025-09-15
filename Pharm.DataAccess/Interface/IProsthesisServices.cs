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
    public interface IProsthesisServices
    {
        public void Add(ProsthesisVM entity);
        public IEnumerable<Prosthesis> GetAll();
        public Prosthesis GetFirstOrDefault(Expression<Func<Prosthesis, bool>> filter);
        public void Remove(Prosthesis entity);
        public void Update(Prosthesis prosthesis);
    }
}
