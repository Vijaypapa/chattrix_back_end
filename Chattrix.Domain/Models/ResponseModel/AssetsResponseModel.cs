using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLAB.Domain.Models.ResponseModel
{
    public class AssetsResponseModel
    {
        public int AssetId { get; set; }

        public int OrganizationId { get; set; }

        public string AssetName { get; set; } = string.Empty;

        public int AssetTypeId { get; set; }

        public string? Capacity { get; set; }

        public string? Unit { get; set; }

        public int Quantity { get; set; }

        public string? Remarks { get; set; }

        public bool IsCylinder { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string AssetTypeName { get; set; } = string.Empty;

        public string OrganizationName { get; set; } = string.Empty;
    }
}
