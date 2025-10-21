using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications
{
    public interface ISpecification<TEntity>
    {
        bool IsSatisfiedBy(TEntity entity);
        Specification<TEntity> And(Specification<TEntity> specification);

        Specification<TEntity> Or(Specification<TEntity> specification);
        Specification<TEntity> Not();
    }
}
