//using Microsoft.EntityFrameworkCore;
//using With_Authorization.DataAccesLayer;
//using With_Authorization.Models;

//namespace With_Authorization.Repository
//{
//    public class ProductRepository : Iproduct
//    {
//        AppDbContext appDbContext;
//        public ProductRepository(AppDbContext appDbContext)
//        {
//            this.appDbContext = appDbContext;
//        }
//        public async Task<int> AddProduct(Product product)
//        {
//            appDbContext.Products.Add(product);
//            appDbContext.SaveChanges();
//            return product.Id;
//        }

//        public async Task<int> DeleteProduct(int id)
//        {
//            var data= await appDbContext.Products.Where((x)=>x.Id==id ).FirstOrDefaultAsync();
//            if (data != null)
//            {
//                appDbContext.Products.Remove(data);
//                appDbContext.SaveChanges();
//                return data.Id;
//            }
//            else
//                return -1;
//        }

//        public async Task<List<Product>> GetAllProducts()
//        {
//            var data = await appDbContext.Products.ToListAsync();
//            return data;
//        }

//        public async Task<Product> GetProductById(int empid)
//        {
//            var data = await appDbContext.Products.Where((x) => x.Id == empid).FirstOrDefaultAsync();
//            if (data != null)
//            {


//                return data;
//            }
//            else
//                return null;
//        }

//        public async  Task<int> UpdateProducte(int id, Product employee)
//        {
//            var data = await appDbContext.Products.Where((x) => x.Id == id).FirstOrDefaultAsync();
//            if (data != null)
//            {  
//                data.Name = employee.Name;
//                data.Description = employee.Description;
//                data.Rate = employee.Rate;
//                data.Barcode = employee.Barcode;
//                data.AddedOn = employee.AddedOn;
//                data.ModifiedOn = employee.ModifiedOn;
//                appDbContext.SaveChanges();

//                return data.Id;
//            }
//            else
//                return -1;

//        }
//    }
//}

using Microsoft.EntityFrameworkCore;
using With_Authorization.DataAccesLayer;
using With_Authorization.Dto;
using With_Authorization.Models;

namespace With_Authorization.Repository
{
    public class ProductRepository : Iproduct
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductRepository(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ CREATE PRODUCT
        public async Task<Product> CreateProduct(ProductDto dto)
        {
            string imagePath = string.Empty;

            if (dto.imagePath != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.imagePath.FileName)}";
                var fullPath = Path.Combine(uploads, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await dto.imagePath.CopyToAsync(stream);

                imagePath = $"uploads/{fileName}";
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Barcode = dto.Barcode,
                Rate = dto.Rate,
                AddedOn = DateTime.Now,
                ModifiedOn = DateTime.Now,
                imagePath = imagePath
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        // ✅ UPDATE PRODUCT
        public async Task<Product?> UpdateProduct(int id, proupdate dto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null) return null;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Barcode = dto.Barcode;
            product.Rate = dto.Rate;
            product.ModifiedOn = dto.ModifiedOn;

            if (dto.imagePath != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.imagePath.FileName)}";
                var fullPath = Path.Combine(uploads, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await dto.imagePath.CopyToAsync(stream);

                product.imagePath = $"uploads/{fileName}";
            }

            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetProductById(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> DeleteProduct(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null) return -1;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return id;
        }
    }
}
