namespace TLAB.Domain.Models.RequestModel
{
    public class QueryRequest<T>
    {
        private SortBy _sortBy;
        /// <summary>
        /// Parameter
        /// </summary>
        public T Params { get; set; }
        /// <summary>
        /// Sort By
        /// </summary>
        public SortBy SortBy
        {
            get
            {
                return _sortBy ?? new SortBy();
            }
            set { _sortBy = value; }
        }
        /// <summary>
        /// Page Number
        /// </summary>
        public int PageNumber { get; set; } = 1;
        /// <summary>
        /// Page Size
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
