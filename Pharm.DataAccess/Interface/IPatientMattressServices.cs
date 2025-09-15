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
    public interface IPatientMattressServices
    {
        public void Add(PatientMattressVM entity);
        public IEnumerable<PatientMattress> GetAll();
        public PatientMattress GetFirstOrDefault(Expression<Func<PatientMattress, bool>> filter);
        public void Remove(PatientMattress entity);
        public void Update(PatientMattress PatientMattress);
    }
}
