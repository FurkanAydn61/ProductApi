
using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CreateProductRequest
    {
        [Required(ErrorMessage = "Ürün adi zorunludur")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Ürün adi 2-100 karakter arasinda olmalidir.")]

        public string Name {get; set;} = string.Empty;

        [StringLength(500, ErrorMessage = "Aciklama en az 500 karakter olmalidir." )] 

        public string Description {get; set;} = string.Empty;

        [Range(0.01, 999999.99, ErrorMessage = "Fiyat 0.01 ile 999999.99 arasinda olmalidir")]

        public decimal Price {get; set;}

        [Range(0, int.MaxValue, ErrorMessage = "Stok miktari negatif olamaz")]

        public int StockQuantity;

    }
}