namespace Prakrishta.Data.Query.Abstractions
{
    public abstract class PaginatedQueryObject<TEntity> : QueryObject<TEntity> where TEntity : class
    {
        public bool IsPagingEnabled { get; private set; }
        public void SetPagination(int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            IsPagingEnabled = true;

        }

        public override IQueryable<TEntity> Apply(IQueryable<TEntity> query)
        {
            query = base.Apply(query);

            if (IsPagingEnabled)
            {
                var skip = (PageNumber - 1) * PageSize ?? 0;
                query = query.Skip(skip).Take(PageSize.GetValueOrDefault());
            }
            return query;
        }
    }
}
