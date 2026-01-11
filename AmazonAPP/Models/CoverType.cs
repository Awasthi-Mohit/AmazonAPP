using System.ComponentModel.DataAnnotations;

namespace AmazonAPP.Models
{
    public class CoverType
    {
        public int id { get; set; }
        [Required]
        public string Name { get; set; }
        public int Categoryid { get; set;  }
        public Category category { get; set; }  
    }
}
