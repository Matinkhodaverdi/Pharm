using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IPhysiotherapyCategoryServices
    {
        public void Add(PhysiotherapyCategory entity);
        public IEnumerable<PhysiotherapyCategory> GetAll();
        public PhysiotherapyCategory GetFirstOrDefault(Expression<Func<PhysiotherapyCategory, bool>> filter);
        public void Update(PhysiotherapyCategory physiotherapyCategory);
        public void Remove(PhysiotherapyCategory entity);
        public void RemoveRange(IEnumerable<PhysiotherapyCategory> entities);
    }
}
