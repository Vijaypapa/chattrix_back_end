namespace TLAB.Domain.Models.RequestModel
{
    public class MaterialModel
    {
        public int? id { get; set; }

        public string materialName { get; set; }    

        public int categoryId { get; set; }

        public int? testLimit { get; set; }
        
        public string? prefix { get; set; }

        public string? fileName { get; set; }

        public string? shortForm { get; set; }

        public string? fileNameForSave { get; set; }

        public string? tableName { get; set; }

        public string? reportURL { get; set; }

        public string? backSheetURL { get; set; }

        public List<int> userList { get; set; }

        public decimal? otherRate { get; set; }

        public decimal govtRate { get; set; }

        public decimal privateRate { get; set; }

        public int orgId { get; set; }
    }
}
