namespace Prakrishta.Data.Query.Abstractions
{
    public abstract class ProjectionQueryObject<TEntity, TResult> : QueryObject<TEntity> where TEntity : class
    {
        protected ProjectionQueryObject()
        {
            SetProjection(BuildProjection);
        }

        protected abstract IQueryable<TResult> BuildProjection(IQueryable<TEntity> query);
    }
}
