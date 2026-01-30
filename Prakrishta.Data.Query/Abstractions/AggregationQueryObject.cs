namespace Prakrishta.Data.Query.Abstractions
{
    public abstract class AggregationQueryObject<TEntity, TResult> : QueryObject<TEntity> where TEntity : class
    {
        protected AggregationQueryObject()
        {
            SetAggregation(BuildAggregation);
        }
        protected abstract TResult BuildAggregation(IQueryable<TEntity> query);
    }
}
