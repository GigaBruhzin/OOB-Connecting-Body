using System.Collections;

namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class BakeryMenu : IEnumerable<BakeryProduct>
    {
        private List<BakeryProduct> products = new List<BakeryProduct>();

        public BakeryMenu()
        {
        }

        public BakeryMenu(IEnumerable<BakeryProduct> items)
        {
            foreach (BakeryProduct item in items)
            {
                Add(item);
            }
        }

        public int Count => products.Count;

        public BakeryProduct this[int i]
        {
            get { return products[i]; }
        }

        public void Add(BakeryProduct product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }
            if (products.Any(p => p.ProductId == product.ProductId))
            {
                throw new ArgumentException($"Product ID {product.ProductId} is already on the menu.");
            }
            products.Add(product);
        }

        public BakeryProduct FindById(int productId)
        {
            return products.FirstOrDefault(p => p.ProductId == productId);
        }

        public List<BakeryProduct> ToList()
        {
            return new List<BakeryProduct>(products);
        }

        public IEnumerator<BakeryProduct> GetEnumerator()
        {
            return products.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
