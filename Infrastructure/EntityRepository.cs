using Domain.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class EntityRepository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly AppDbContext _dbContext;
        public EntityRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Task AddAsync(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
            return _dbContext.SaveChangesAsync();
        }

        public Task DeleteAsync(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            return _dbContext.SaveChangesAsync();
        }

        public virtual async Task<TEntity?> GetByIdAsync(object id)
        {
            if (id == null)
                throw new ArgumentNullException(nameof(id));

            var entityType = _dbContext.Model.FindEntityType(typeof(TEntity));
            var key = entityType?.FindPrimaryKey()?.Properties.FirstOrDefault();

            if (key == null)
                throw new InvalidOperationException($"Entity {typeof(TEntity).Name} does not have a primary key defined.");

            var keyName = key.Name;

            return await _dbContext.Set<TEntity>()
                .FirstOrDefaultAsync(e => EF.Property<object>(e, keyName)!.Equals(id));
        }
        public virtual async Task<IEnumerable<TEntity>> ListAsync()
        {
            return await _dbContext.Set<TEntity>().ToListAsync();
        }

        public Task UpdateAsync(TEntity entity)
        {

            _dbContext.Set<TEntity>().Update(entity);
            return _dbContext.SaveChangesAsync();
        }


    }

}
