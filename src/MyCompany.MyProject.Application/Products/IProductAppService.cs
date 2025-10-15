using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MyCompany.MyProject.Products.Dto;
using System.Threading.Tasks;

namespace MyCompany.MyProject.Products
{
    public interface IProductAppService : IApplicationService
    {
        Task<ListResultDto<ProductDto>> GetAllAsync();
        Task<ProductDto> GetAsync(EntityDto<int> input);
        Task<ProductDto> CreateAsync(CreateOrEditProductDto input);
        Task<ProductDto> UpdateAsync(CreateOrEditProductDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}
