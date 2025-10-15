using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using MyCompany.MyProject.Authorization;
using MyCompany.MyProject.Products.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyCompany.MyProject.Products
{
    [AbpAuthorize(PermissionNames.Pages_Products)]
    public class ProductAppService : ApplicationService, IProductAppService
    {
        private readonly IRepository<Product, int> _productRepository;

        public ProductAppService(IRepository<Product, int> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ListResultDto<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllListAsync();
            var dtos = ObjectMapper.Map<List<ProductDto>>(products);
            return new ListResultDto<ProductDto>(dtos);
        }

        public async Task<ProductDto> GetAsync(EntityDto<int> input)
        {
            var product = await _productRepository.GetAsync(input.Id);
            return ObjectMapper.Map<ProductDto>(product);
        }

        [AbpAuthorize(PermissionNames.Pages_Products_Create)]
        public async Task<ProductDto> CreateAsync(CreateOrEditProductDto input)
        {
            var entity = ObjectMapper.Map<Product>(input);
            var inserted = await _productRepository.InsertAsync(entity);
            return ObjectMapper.Map<ProductDto>(inserted);
        }

        [AbpAuthorize(PermissionNames.Pages_Products_Edit)]
        public async Task<ProductDto> UpdateAsync(CreateOrEditProductDto input)
        {
            var product = await _productRepository.GetAsync(input.Id.Value);
            ObjectMapper.Map(input, product);
            await _productRepository.UpdateAsync(product);
            return ObjectMapper.Map<ProductDto>(product);
        }

        [AbpAuthorize(PermissionNames.Pages_Products_Delete)]
        public async Task DeleteAsync(EntityDto<int> input)
        {
            await _productRepository.DeleteAsync(input.Id);
        }
    }
}
