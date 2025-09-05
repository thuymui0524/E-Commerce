using System.ComponentModel.DataAnnotations.Schema;

namespace sunshop.Models
{
    public class Cart
    {
        public int CartId { get; set; }
        
        public int?  UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public virtual User Customer { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }

}
