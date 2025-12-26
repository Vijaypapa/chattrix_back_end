namespace Chattrix.Domain.Common.Custom.Shared
{
    public class PagedResult<T>
    {
        #region search params

        //public string SortBy { get; set; }
        //public bool IsSortDescending { get; set; } = false;
        public List<GridHelper.Filter> WhereClauses { get; set; } = new List<GridHelper.Filter>();

        #endregion

        public IEnumerable<T> Items { get; set; }
        public int TotalItemCount { get; set; }
        public int CurPageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItemCount / PageSize);
        public PagedResult() { }

        public PagedResult(IEnumerable<T> items, int totalItems, int pageNumber, int pageSize)
        {
            Items = items;
            TotalItemCount = totalItems;
            CurPageNumber = pageNumber;
            PageSize = pageSize;
        }

        public PagedResult(int pageNumber, int pageSize, string sortBy, bool isSortDescending, List<GridHelper.Filter> filters)
        {
            CurPageNumber = pageNumber;
            PageSize = pageSize;
            WhereClauses = filters;
            //SortBy = sortBy;
            //IsSortDescending = isSortDescending;
        }
    }

    public class GridHelper
    {
        public enum Operator
        {
            Equals,
            Contains,
            GreaterThan,
            GreaterThanOrEqual,
            LessThan,
            LessThanOrEqualTo,
            StartsWith,
            EndsWith,
            NotEqual
        }

        public class Filter
        {
            public string PropertyName { get; set; }
            public string Value { get; set; }
            public Operator QueryOperator { get; set; }
        }
    }
}
