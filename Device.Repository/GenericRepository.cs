using Device.Repository.Data;
using Microsoft.EntityFrameworkCore;
using Talabat.Core;
using Talabat.Core.Repositories_and_Contracts;
using Talabat.Core.Specifications;

namespace Talabat.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly DeviceDbcontext _dbcontext;

        public GenericRepository(DeviceDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        #region Without Spec
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            //if (typeof(T) == typeof(Product))
            //{
            //    return (IEnumerable<T>)await _dbcontext.Set<Product>().Include(p => p.Brand).Include(p => p.Category).ToListAsync();
            //}
            return await _dbcontext.Set<T>().ToListAsync();
        }
        public async Task<T?> GetAysnc(int Id)
        {
            return await _dbcontext.Set<T>().FindAsync(Id);
        }

        #endregion
        public async Task<IEnumerable<T>> GetAllWithSpec(ISpecifications<T> Spct)
        {
            //return await SpecificationEvalutor<T>.GetQuery(_dbcontext.Set<T>() , Spct).ToListAsync();
            return await ApplySpecification(Spct).ToListAsync(); 
            
        }


        public async Task<T> GetByIdSpec(ISpecifications<T> Spct)
        {
            return await ApplySpecification(Spct).FirstOrDefaultAsync();
        }
        private IQueryable<T> ApplySpecification(ISpecifications <T> Spct)
        {
            return SpecificationEvalutor<T>.GetQuery(_dbcontext.Set<T>(), Spct);
        }
    }
}
