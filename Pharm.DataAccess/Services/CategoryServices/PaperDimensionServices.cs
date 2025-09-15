using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class PaperDimensionServices : IPaperDimensionServices
    {
        private readonly ApplicationDbContext _db;

        public PaperDimensionServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PaperDimensionVM entity)
        {
            _db.PaperDimensions.Add(entity.PaperDimension);
            _db.SaveChanges();
        }

        public IEnumerable<PaperDimension> GetAll()
        {
            IEnumerable<PaperDimension> query = _db.PaperDimensions.Include(x=>x.PaperChannel);
            return query;
        }

        public PaperDimension GetFirstOrDefault(Expression<Func<PaperDimension, bool>> filter)
        {
            IQueryable<PaperDimension> query = _db.PaperDimensions;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(PaperDimension entity)
        {
            _db.PaperDimensions.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<PaperDimension> entities)
        {
            _db.PaperDimensions.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(PaperDimension obj)
        {
            var ObjPaperDimension=_db.PaperDimensions.FirstOrDefault(X=> X.Id == obj.Id);
            if (ObjPaperDimension != null)
            {
                ObjPaperDimension.Length = obj.Length;
                ObjPaperDimension.Width = obj.Width;
                ObjPaperDimension.PaperChannelId = obj.PaperChannelId;
            }
           
            _db.SaveChanges();
        }
    }
}
