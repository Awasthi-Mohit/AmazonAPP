using System.ComponentModel.DataAnnotations;

namespace AmazonAPP.Models
{
    public class Category
    {
        public int id { get; set; }
        [Required]
        public string name { get; set; }
    }
}
