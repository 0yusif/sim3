namespace sim2n.Areas.Admin.ViewModels
{
    public class UpdatePortfolioVM
    {
        public string Image { get; set; }
        public string? Title { get; set; }
        public string? Category { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
