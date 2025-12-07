using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace FableNest.Models
    
{
    public class Category
    {
         public int CategoryId{ get; set; }
        [MaxLength(50)]
        [Required]
        [DisplayName("Category Name")]
        public string Name { get; set; }
        [Range(1,100)]
        public int  DisplayOrder { get; set; }
    }
}
