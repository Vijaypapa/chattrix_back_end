using Microsoft.EntityFrameworkCore;

namespace TLAB.Domain.Models.ResponseModel
{
    public class PaginatedList<T>
    {
        /// <summary>
        /// Items
        /// </summary>
        public IReadOnlyCollection<T> Items { get; set; }
        /// <summary>
        /// Page number
        /// </summary>
        public int PageNumber { get; set; }
        /// <summary>
        /// Total pages
        /// </summary>
        public int TotalPages { get; set; }
        /// <summary>
        /// Total count 
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// Page size
        /// </summary>
        public int PageSize { get; set; }

        public PaginatedList() { }
        public PaginatedList(IReadOnlyCollection<T> items, int count, int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            TotalCount = count;
            Items = items;
            PageSize = pageSize;
        }
        /// <summary>
        /// Has previous page
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;
        /// <summary>
        /// Has next page
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PaginatedList<T>(items, count, pageNumber, pageSize);
        }
    }
}