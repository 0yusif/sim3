using System.ComponentModel.DataAnnotations;

namespace sim2n.Areas.Admin.ViewModels
{
    public class CreatePortfolioVM
    {
        [Required]
        public IFormFile Photo { get; set; }
        [Required(ErrorMessage = "Kartın başlığı (Title) boş qala bilməz!")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Kartın kateqoriyasi (Category) boş qala bilməz!")]
        public string Category { get; set; }
    }
}
