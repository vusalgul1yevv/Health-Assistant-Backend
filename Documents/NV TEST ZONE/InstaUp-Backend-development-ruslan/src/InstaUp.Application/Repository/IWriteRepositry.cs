using InstaUp.Domain.Entities.Comunity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Repository
{
    public interface IWriteRepositry<T> where T : BaseEntity, IBaseEntity
    {
        Task<bool> AddAsync(T entity, bool tracking = true);
        Task<bool> AddRangeAsync(List<T> entities, bool tracking = true);
        bool Update(T entity, bool tracking = true);
        bool UpdateRange(List<T> entities, bool tracking = true);
        Task<bool> DeleteAsync(T entity, bool tracking = true);
        bool DeleteRange(List<T> entities, bool tracking = true);   
        Task<bool> DeleteAsync(string id, bool tracking = true);
    }
}
