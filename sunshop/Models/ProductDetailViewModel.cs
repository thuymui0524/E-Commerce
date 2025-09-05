namespace sunshop.Models
{
    public class ProductDetailViewModel
    {
        public Product Product { get; set; }
        public List<string> AvailableSizes { get; set; }
        public List<string> AvailableColors { get; set; }
        public List<string> DetailImages { get; set; }
        public List<Product> RelatedProducts { get; set; }

    }

}
