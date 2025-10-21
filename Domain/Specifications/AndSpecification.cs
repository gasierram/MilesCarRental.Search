using System.Formats.Tar;
using System.Linq.Expressions;

namespace Domain.Specifications
{
    internal class AndSpecification<TEntity> : Specification<TEntity>
    {
        private readonly Specification<TEntity> _left;
        private readonly Specification<TEntity> _right;

        public AndSpecification(Specification<TEntity> left, Specification<TEntity> right)
        {
            _left = left;
            _right = right;
        }

        public override Expression<Func<TEntity, bool>> ToExpression()
        {
            var leftExpression = _left.ToExpression();
            var rightExpression = _right.ToExpression();
            var parameter = Expression.Parameter(typeof(TEntity));
            var combined = Expression.AndAlso(
                Expression.Invoke(leftExpression, parameter),
                Expression.Invoke(rightExpression, parameter)
            );
            return Expression.Lambda<Func<TEntity, bool>>(combined, parameter);
        }

    }
}