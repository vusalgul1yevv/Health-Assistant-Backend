using InstaUp.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Infrastructure.Services
{
    public sealed class UnitOfWork(InstaUpDbContext context) : IUnitOfWork
    {
        public async ValueTask DisposeAsync()
        =>await context.DisposeAsync();

        public IReadRepository<T> GetReadRepository<T>() where T : BaseEntity, IBaseEntity
        => new ReadRepository<T>(context);

        public IWriteRepositry<T> GetWriteRepository<T>() where T : BaseEntity, IBaseEntity
        => new WriteRepository<T>(context);

        public int SaveChanges()
        => context.SaveChanges();

        public async Task<int> SaveChangesAsync()
       =>await context.SaveChangesAsync();
    }
}
