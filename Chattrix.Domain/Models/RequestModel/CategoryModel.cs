using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLAB.Domain.Models.RequestModel
{
    public class CategoryModel
    {
        public int? id { get; set; }

        public string categoryName { get; set; } 

        public string? categoryPrefix { get; set; }

        public bool isActive { get; set; }
    }
}
