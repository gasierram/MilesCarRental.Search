using System.Linq.Expressions;

namespace Domain.Specifications
{
    internal class NotSpecification<TEntity> : Specification<TEntity>
    {
        private readonly Specification<TEntity> _spec;

        public NotSpecification(Specification<TEntity> spec)
        {
            _spec = spec;
        }

        public override Expression<Func<TEntity, bool>> ToExpression()
        {
            var expr = _spec.ToExpression();
            var param = Expression.Parameter(typeof(TEntity));
            var body = Expression.Not(Expression.Invoke(expr, param));
            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }
    }
}