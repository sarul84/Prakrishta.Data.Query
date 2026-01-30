namespace Prakrishta.Data.Query.Builders
{
    using Prakrishta.Data.Query.Abstractions;
    using System.Linq.Expressions;

    public class QueryObjectBuilder<TEntity> where TEntity : class
    {
        private readonly QueryObject<TEntity> _qo;

        public QueryObjectBuilder(QueryObject<TEntity> qo)
        {
            _qo = qo;
        }

        public QueryObjectBuilder<TEntity> Where(Expression<Func<TEntity, bool>> criteria)
        {
            _qo.Criteria = criteria;
            return this;
        }

        public QueryObjectBuilder<TEntity> Include(Expression<Func<TEntity, object>> include)
        {
            _qo.Includes.Add(include);
            return this;
        }

        public QueryObjectBuilder<TEntity> OrderBy(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy)
        {
            _qo.OrderBy = orderBy;
            return this;
        }

        public QueryObjectBuilder<TEntity> Project<TResult>(
            Func<IQueryable<TEntity>, IQueryable<TResult>> projection)
        {
            _qo.SetProjection(projection);
            return this;
        }

        public QueryObjectBuilder<TEntity> Aggregate<TResult>(
            Func<IQueryable<TEntity>, TResult> aggregation)
        {
            _qo.SetAggregation(aggregation);
            return this;
        }

        public QueryObjectBuilder<TEntity> Paginate(int pageNumber, int pageSize)
        {
            _qo.PageNumber = pageNumber;
            _qo.PageSize = pageSize;
            return this;
        }

        public QueryObjectBuilder<TEntity> SoftDeleteFilter(bool enabled = true)
        {
            _qo.ApplySoftDeleteFilter = enabled;
            return this;
        }

        public QueryObjectBuilder<TEntity> AddDynamicFilter(
            Func<IQueryable<TEntity>, IQueryable<TEntity>> filter)
        {
            _qo.DynamicFilters.Add(filter);
            return this;
        }

        public QueryObject<TEntity> Build() => _qo;
    }
}
