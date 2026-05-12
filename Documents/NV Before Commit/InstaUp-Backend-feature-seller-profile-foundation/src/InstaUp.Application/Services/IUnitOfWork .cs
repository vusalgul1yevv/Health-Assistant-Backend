using InstaUp.Application.Repository;
using InstaUp.Domain.Entities.Comunity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Services
{
    public interface IUnitOfWork:IAsyncDisposable
    {
        IReadRepository<T> GetReadRepository<T>() where T : BaseEntity ,IBaseEntity;
        IWriteRepositry<T> GetWriteRepository<T>() where T : BaseEntity, IBaseEntity;

        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}
