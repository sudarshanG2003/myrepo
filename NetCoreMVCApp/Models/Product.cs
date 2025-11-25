using System.ComponentModel.DataAnnotations;

namespace NetCoreMVCApp.Models
{
    public class Product
    {
        [Required(ErrorMessage ="Product Name is Required")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Product Name is Required")]

        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Company Name is Required")]

        public int Price { get; set; }



    }
}
