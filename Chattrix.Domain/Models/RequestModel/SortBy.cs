
using Chattrix.Domain.Enum;

namespace TLAB.Domain.Models.RequestModel
{
    public class SortBy
    {
        public string? Key { get; set; }
        public OrderBy OrderBy { get; set; } = OrderBy.Ascending;
    }
}
