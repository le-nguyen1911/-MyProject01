using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MyCompany.MyProject.Products.Dto
{
    public class CreateOrEditProductDto : EntityDto<int?>
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
    }
}
