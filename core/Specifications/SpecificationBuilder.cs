
using System.Linq.Expressions;

namespace core.Specifications
{
    public class SpecificationBuilder<T> where T : class
    {
        private readonly Specification<T> _specification;

        public SpecificationBuilder(Expression<Func<T, bool>>? criteria = null)
        {
            _specification = new Specification<T>(criteria);
        }

        public SpecificationBuilder<T> Where(
            Expression<Func<T, bool>> criteria)
        {
            _specification.AddCriteria(criteria);
            return this;
        }

        public SpecificationBuilder<T> AddInclude(
            Expression<Func<T, object>> includeExpression)
        {
            _specification.AddInclude(includeExpression);
            return this;
        }

        public SpecificationBuilder<T> AddInclude(string includeString)
        {
            _specification.AddInclude(includeString);
            return this;
        }

        public SpecificationBuilder<T> OrderBy(
            Expression<Func<T, object>> orderByExpression)
        {
            _specification.ApplyOrderBy(orderByExpression);
            return this;
        }

        public SpecificationBuilder<T> OrderByDescending(
            Expression<Func<T, object>> orderByDescendingExpression)
        {
            _specification.ApplyOrderByDescending(orderByDescendingExpression);
            return this;
        }

        public SpecificationBuilder<T> ApplyPaging(int pageNumber, int pageSize)
        {
            var skip = (pageNumber - 1) * pageSize;
            _specification.ApplyPaging(skip, pageSize);
            return this;
        }

        public SpecificationBuilder<T> AsNoTracking()
        {
            _specification.ApplyNoTracking();
            return this;
        }

        public ISpecification<T> Build()
        {
            return _specification;
        }
    }
}
