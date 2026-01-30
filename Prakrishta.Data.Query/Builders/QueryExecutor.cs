namespace Prakrishta.Data.Query.Builders
{
    using Microsoft.EntityFrameworkCore;
    using Prakrishta.Data.Query.Abstractions;
    using Prakrishta.Data.Query.Interfaces;

    public class QueryExecutor(DbContext db)
    {
        private readonly DbContext _db = db;

        public async Task<TResult> ExecuteAsync<TEntity, TResult>(
            QueryObject<TEntity> qo,
            CancellationToken cancellationToken = default)
            where TEntity : class
        {
            IQueryable<TEntity> query = _db.Set<TEntity>().AsQueryable();

            if (qo.ApplySoftDeleteFilter && typeof(ISoftDeletable).IsAssignableFrom(typeof(TEntity)))
            {
                query = query.Where(e => !((ISoftDeletable)e).IsDeleted);
            }

            query = qo.Apply(query);

            foreach (var filter in qo.DynamicFilters)
                query = filter(query);

            if (qo.AggregationDelegate is Func<IQueryable<TEntity>, TResult> agg)
                return agg(query);

            if (qo.ProjectionDelegate is Func<IQueryable<TEntity>, IQueryable<TResult>> proj)
            {
                var projected = proj(query);
                return (TResult)(object)await projected.ToListAsync(cancellationToken);
            }

            if (typeof(TResult) == typeof(IReadOnlyList<TEntity>))
            {
                var list = await query.ToListAsync(cancellationToken);
                return (TResult)(object)list;
            }

            throw new InvalidOperationException(
                $"QueryObject does not define projection or aggregation for TResult={typeof(TResult).Name}");
        }
    }
}
