using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Specifications;

namespace Talabat.Core.Repositories_and_Contracts
{
    public interface IGenericRepository <T> where T : BaseEntity
    {
        #region Without Specification
        Task<T?> GetAysnc(int Id);
        Task<IEnumerable<T>> GetAllAsync();
        #endregion
        Task<IEnumerable<T>> GetAllWithSpec(ISpecifications<T> Spct);
        Task <T> GetByIdSpec( ISpecifications <T> Spct);

    }
}
