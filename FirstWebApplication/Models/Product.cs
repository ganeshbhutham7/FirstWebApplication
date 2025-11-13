using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FirstWebApplication.Models
{
    public class Product
    {
        [Required(ErrorMessage ="Empty productId is not allowed")]
        [RegularExpression("^[A-Z]{3,3}[0-9]{3,3}$",ErrorMessage ="Invalid ProductId")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string ProductId { set; get; }

        [Required(ErrorMessage ="Empty ProductName is Not allowed")]
        [MinLength(4,ErrorMessage ="ProductName size LessThan 4 latters not allowed ")]
        [MaxLength(50,ErrorMessage = "ProductName size should not exceed 50 letters")]
        public string ProductName { set; get; }

        [Required(ErrorMessage = "Empty Quantity is Not allowed")]
        [MinLength(4,ErrorMessage = "Quantity size LessThan 4 latters not allowed ")]
        [MaxLength(15,ErrorMessage = "ProductName size should not exceed 50 letters")]
        public string Quantity { set; get; }

        [Required(ErrorMessage = "Empty Price is Not allowed")]
        [Range(1,10000,ErrorMessage ="Invalid Price")]
        public decimal Price {  set; get; }
    }
}