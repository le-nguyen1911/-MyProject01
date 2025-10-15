using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;

namespace MyCompany.MyProject.Products
{
    public class Product : FullAuditedEntity
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
    }
}
