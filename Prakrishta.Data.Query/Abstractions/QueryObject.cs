namespace Prakrishta.Data.Query.Abstractions
{
    using System.Linq.Expressions;
    using Microsoft.EntityFrameworkCore;

    public abstract class QueryObject<TEntity> where TEntity : class
    {
        public Expression<Func<TEntity, bool>>? Criteria { get; set; }
        public List<Expression<Func<TEntity, object>>> Includes { get; } = new();
        public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? OrderBy { get; set; }

        internal Delegate? ProjectionDelegate { get; private set; }
        internal Delegate? AggregationDelegate { get; private set; }

        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }

        public bool ApplySoftDeleteFilter { get; set; } = true;

        public List<Func<IQueryable<TEntity>, IQueryable<TEntity>>> DynamicFilters { get; } = new();

        protected internal void SetProjection<TResult>(Func<IQueryable<TEntity>, IQueryable<TResult>> projection)
            => ProjectionDelegate = projection;

        protected internal void SetAggregation<TResult>(Func<IQueryable<TEntity>, TResult> aggregation)
            => AggregationDelegate = aggregation;

        public virtual IQueryable<TEntity> Apply(IQueryable<TEntity> query)
        {
            if (Criteria is not null)
                query = query.Where(Criteria);

            foreach (var include in Includes)
                query = query.Include(include);

            if (OrderBy is not null)
                query = OrderBy(query);

            return query;
        }
    }
}
