

using System.Linq.Expressions;

namespace InstaUp.Infrastructure.Repository
{
    public sealed class ReadRepository<T>(InstaUpDbContext context) : IReadRepository<T> where T : BaseEntity, IBaseEntity
    {

       
        private DbSet<T> Table => context.Set<T>(); 

        private IQueryable<T> Query(bool tracking = true) => tracking ? Table.AsQueryable() : Table.AsNoTracking();
        public Task<bool> AnyAsync(Expression<Func<T, bool>> method)
        => Table.AnyAsync(method);

        public IQueryable<T> GetAll(bool tracking = true)
         => Query(tracking);

        public async Task<T> GetByIdAsync(string id, bool tracking = true)
        => await Query(tracking).FirstOrDefaultAsync(e => e.Id == Guid.Parse(id));

        public IQueryable<T> GetPagination(int page, int size, bool tracking = true)
        => Query(tracking).Skip((page - 1) * size).Take(size);  

        public async Task<T> GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true)
        => await Query(tracking).FirstOrDefaultAsync(method);   

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> method, bool tracking = true)
        =>  Query(tracking).Where(method);

        
    }
}
