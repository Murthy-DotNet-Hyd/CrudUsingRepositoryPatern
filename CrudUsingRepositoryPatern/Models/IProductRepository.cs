namespace CrudUsingRepositoryPatern.Models
{
   
    
        public interface IProductRepository
        {
            List<Product> GetAll();
            Product GetById(int id);
            void Add(Product emp);
            void Update(Product emp);
            void Delete(int id);
        }
 }

