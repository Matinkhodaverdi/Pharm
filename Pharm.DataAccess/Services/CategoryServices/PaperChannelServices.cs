using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class PaperChannelServices : IPaperChannelServices
    {
        private readonly ApplicationDbContext _db;

        public PaperChannelServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PaperChannel entity)
        {
            _db.PaperChannels.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<PaperChannel> GetAll()
        {
            IEnumerable<PaperChannel> query = _db.PaperChannels;
            return query;
        }

        public PaperChannel GetFirstOrDefault(Expression<Func<PaperChannel, bool>> filter)
        {
            IQueryable<PaperChannel> query = _db.PaperChannels;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(PaperChannel entity)
        {
            _db.PaperChannels.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<PaperChannel> entities)
        {
            _db.PaperChannels.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(PaperChannel paperChannel)
        {
            _db.PaperChannels.Update(paperChannel);
            _db.SaveChanges();
        }
    }
}
