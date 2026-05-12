using InstaUp.Domain.Entities.Comunity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Repository
{
    public interface IReadRepository<T> where T : BaseEntity,IBaseEntity
    {
        IQueryable<T> GetPagination(int page, int size, bool tracking = true);  
        IQueryable<T> GetAll(bool tracking = true);
        Task<T> GetByIdAsync(string id, bool tracking = true);
        IQueryable<T> GetWhere(Expression<Func<T, bool>> method, bool tracking = true);
        Task<T> GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true);
        Task<bool> AnyAsync(Expression<Func<T, bool>> method);
    }
}
