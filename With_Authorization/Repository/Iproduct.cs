using With_Authorization.Dto;
using With_Authorization.Models;

namespace With_Authorization.Repository
{
    public interface Iproduct
    {
        //Task<List<Product> >GetAllProducts();
        //Task<Product> GetProductById(int empid);
        //Task<int> AddProduct(Product employee);
        //Task<int> UpdateProducte(int id, Product employee);
        //Task<int> DeleteProduct(int id);
        Task<Product> CreateProduct(ProductDto dto);
        Task<Product?> UpdateProduct(int id, proupdate dto);

        Task<List<Product>> GetAllProducts();
        Task<Product> GetProductById(int id);
        Task<int> DeleteProduct(int id);
    }
}







