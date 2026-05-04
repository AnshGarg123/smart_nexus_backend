//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using With_Authorization.Models;
//using With_Authorization.Repository;

//namespace With_Authorization.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ProductController : ControllerBase
//    {
//        Iproduct iproduct;
//        public ProductController(Iproduct iproduct)
//        {
//            this.iproduct = iproduct;
//        }
//        [HttpGet]
//        //[Authorize]
//        public async Task<IActionResult> getallemp()
//        {
//            var data = await iproduct.GetAllProducts();
//            return Ok(data);
//        }
//        [HttpGet("{id}")]
//        //[Authorize(Roles = "user")]
//        //[Authorize]

//        public async Task<IActionResult> GetEmployeeById(int id)
//        {
//            var ar = await iproduct.GetProductById(id);
//            if (ar != null)
//            {
//                return Ok(ar);
//            }
//            else
//            {
//                return NotFound();
//            }
//        }
//        [HttpPost]
//        //[Authorize]
//        //[Authorize(Roles = "admin")]
//        public async Task<IActionResult> AddEmployee(Product product)
//        {
//            var ar = await iproduct.AddProduct(product);
//            return Ok(ar);
//        }
//        [HttpPut]
//        //[Authorize]
//        //[Authorize(Roles = "admin")]

//        public async Task<IActionResult> UpdateEmployee(int id, Product product)
//        {
//            int ar = await iproduct.UpdateProducte(id, product);
//            if (ar > 0)
//            {
//                return Ok(ar);
//            }
//            else
//            {
//                return NotFound();
//            }
//        }
//        [HttpDelete("{id}")]
//       // [Authorize]
//        //[Authorize(Roles = "admin")]
//        public async Task<IActionResult> DeleteEmployee(int id)
//        {
//            int ar = await iproduct.DeleteProduct(id);
//            if (ar > 0)
//            {
//                return Ok(ar);
//            }
//            else
//            {
//                return NotFound();
//            }
//        }

//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using With_Authorization.Dto;
using With_Authorization.Repository;

namespace With_Authorization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly Iproduct _product;

        public ProductController(Iproduct iproduct)
        {
            _product = iproduct;
        }

        // ✅ CREATE
        [HttpPost]
        //[Authorize(Roles = "admin")]

        public async Task<IActionResult> Create([FromForm] ProductDto dto)
        {
            var result = await _product.CreateProduct(dto);
            return Ok(result);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(int id, [FromForm] proupdate dto)
        {
            var result = await _product.UpdateProduct(id, dto);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet]
      
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _product.GetAllProducts());
        }

        [HttpGet("{id}")]
      
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _product.GetProductById(id);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        //[Authorize (Roles ="admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _product.DeleteProduct(id);
            if (result == -1) return NotFound();

            return Ok(result);
        }
    }
}
