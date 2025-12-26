using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLAB.Domain.Models.ResponseModel
{
    public class OrganizationResponseModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public int? PinCode { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? MobileNumber { get; set; }
        public string? GstNumber { get; set; }
        public string? RegistrationNumber { get; set; }

        public decimal? TaxCgst { get; set; }

        public decimal? TaxSgst { get; set; }

        public decimal? TaxIgst { get; set; }

        public string? Taxmastercol { get; set; }

    }
}
