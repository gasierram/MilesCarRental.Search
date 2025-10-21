using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications
{
    public abstract class Specification<TEntity> : ISpecification<TEntity>
    {
        public abstract Expression<Func<TEntity, bool>> ToExpression();

        public Specification<TEntity> And(Specification<TEntity> specification)
            => new AndSpecification<TEntity>(this, specification);

        public Specification<TEntity> Or(Specification<TEntity> specification)
            => new OrSpecification<TEntity>(this, specification);

        public Specification<TEntity> Not()
        {
            return new NotSpecification<TEntity>(this);
        }

        public bool IsSatisfiedBy(TEntity entity)
        {
            return ToExpression().Compile().Invoke(entity);
        }
    }
}
