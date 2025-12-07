using System.ComponentModel;
using System.ComponentModel.DataAnnotations;




namespace FableNest.Models.Models;
public class Category
{
    public int CategoryId { get; set; }
    [MaxLength(50)]
    [Required (ErrorMessage="Name must be Entered")]
    [DisplayName("Category Name")]
    public string Name { get; set; }
    [Range(1, 100)]
    public int DisplayOrder { get; set; }

    public Month Month { get; set; }

    //public IFormFile photo { get; set; }
}
public enum Month
{
    January , Feb , March ,April ,May,
}

