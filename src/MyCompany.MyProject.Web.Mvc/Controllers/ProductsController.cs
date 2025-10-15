using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using MyCompany.MyProject.Controllers;

namespace MyCompany.MyProject.Web.Mvc.Controllers
{
    [AbpMvcAuthorize] 
    public class ProductsController : MyProjectControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
