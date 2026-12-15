
using System.Linq.Expressions;

namespace core.Specifications
{
    public class Specification<T> : ISpecification<T> where T : class
    {
        public Expression<Func<T, bool>>? Criteria { get; private set; }

        public List<Expression<Func<T, object>>> Includes { get; } = new();

        public List<string> IncludeStrings { get; } = new();

        public Expression<Func<T, object>>? OrderBy { get; private set; }

        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        public int? Skip { get; private set; }

        public int? Take { get; private set; }

        public bool IsPagingEnabled { get; private set; }

        public bool AsNoTracking { get; private set; }

        public Specification(Expression<Func<T, bool>>? criteria = null)
        {
            Criteria = criteria;
        }

        public void AddCriteria(Expression<Func<T, bool>> criteria)
        {
            if (Criteria == null)
            {
                Criteria = criteria;
                return;
            }

            var parameter = Expression.Parameter(typeof(T), "x");

            var left = new ReplaceParameterVisitor(
                Criteria.Parameters[0],
                parameter).Visit(Criteria.Body);

            var right = new ReplaceParameterVisitor(
                criteria.Parameters[0],
                parameter).Visit(criteria.Body);

            Criteria = Expression.Lambda<Func<T, bool>>(
                Expression.AndAlso(left!, right!),
                parameter);
        }

        public void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        public void AddInclude(string includeString)
        {
            IncludeStrings.Add(includeString);
        }

        public void ApplyOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
            OrderByDescending = null;
        }

        public void ApplyOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
        {
            OrderByDescending = orderByDescendingExpression;
            OrderBy = null;
        }

        public void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }

        public void ApplyNoTracking()
        {
            AsNoTracking = true;
        }

        private class ReplaceParameterVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression _oldParameter;
            private readonly ParameterExpression _newParameter;

            public ReplaceParameterVisitor(
                ParameterExpression oldParameter,
                ParameterExpression newParameter)
            {
                _oldParameter = oldParameter;
                _newParameter = newParameter;
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node == _oldParameter
                    ? _newParameter
                    : base.VisitParameter(node);
            }
        }
    }
}
