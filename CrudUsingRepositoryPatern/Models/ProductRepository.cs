namespace CrudUsingRepositoryPatern.Models
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> Products = new List<Product>()
        {
            new Product { Id = 1, Name = "BAG", price = 3000 },
            new Product { Id = 2, Name = "PEN", price = 50 }
        };
        public List<Product> GetAll()
        {
            return Products;
        }

        public Product GetById(int id)
        {
            return Products.FirstOrDefault(e => e.Id == id);
        }

        public void Add(Product emp)
        {
            Products.Add(emp);
        }

        public void Update(Product pro)
        {
            var existing = Products.FirstOrDefault(e => e.Id == pro.Id);
            if (existing != null)
            {
                existing.Name = pro.Name;
                existing.price = pro.price;
               
            }
        }

        public void Delete(int id)
        {
            var pro = Products.FirstOrDefault(e => e.Id == id);
            if (pro != null)
            {
                Products.Remove(pro);
            }
        }


    }
}
