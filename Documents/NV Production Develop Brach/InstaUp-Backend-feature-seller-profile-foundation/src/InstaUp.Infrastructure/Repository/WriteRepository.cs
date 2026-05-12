using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Infrastructure.Repository
{
    public sealed class WriteRepository<T>(InstaUpDbContext context) : IWriteRepositry<T> where T : BaseEntity, IBaseEntity
    {

        private DbSet<T> Table => context.Set<T>();

        private IQueryable<T> Query(bool tracking = true) => tracking ? Table.AsQueryable() : Table.AsNoTracking();
        public async Task<bool> AddAsync(T entity, bool tracking = true)
        {
            EntityEntry<T> addEntity = await Table.AddAsync(entity);

            return addEntity.State == EntityState.Added;
        }

        public async Task<bool> AddRangeAsync(List<T> entities, bool tracking = true)
        {
          await Table.AddRangeAsync(entities);
            return true;    
        }

        public async Task<bool> DeleteAsync(T entity, bool tracking = true)
        {
            await DeleteAsync(entity);
            return true;    
        }

        public async Task<bool> DeleteAsync(string id, bool tracking = true)
        {
         var entity = await Query(tracking).FirstOrDefaultAsync(e => e.Id == Guid.Parse(id));
            
            Table.Remove(entity);
            return true;
        }

        public bool DeleteRange(List<T> entities, bool tracking = true)
        {
            Table.RemoveRange(entities);
            return true;
        }

        public bool Update(T entity, bool tracking = true)
        {
            EntityEntry<T> updateEntity = Table.Update(entity);
            return updateEntity.State == EntityState.Modified;
        }

        public bool UpdateRange(List<T> entities, bool tracking = true)
        {
           Table.UpdateRange(entities);
            return true;    
        }
    }
}
