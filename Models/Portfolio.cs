using System.ComponentModel.DataAnnotations;

namespace sim2n.Models
{
    public class Portfolio:BaseEntity
    {
        [Required]
        public string Image { get; set; }
        [Required(ErrorMessage = "Kartın başlığı (Title) boş qala bilməz!")]
        [MaxLength(100, ErrorMessage = "Kartın başlığı (Title) 100 karakterden uzun ola bilməz!")]
        [MinLength(3, ErrorMessage = "Kartın başlığı (Title) 3 karakterden kısa ola bilməz!")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Kartın kateqoriyasi (Category) boş qala bilməz!")]
        [MaxLength(50, ErrorMessage = "Kartın kateqoriyasi (Category) 50 karakterden uzun ola bilməz!")]
        [MinLength(3, ErrorMessage = "Kartın kateqoriyasi (Category) 3 karakterden kısa ola bilməz!")]
        public string Category { get; set; }
    }
}
