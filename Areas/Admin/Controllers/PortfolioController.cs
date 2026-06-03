using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sim2n.Areas.Admin.ViewModels;
using sim2n.DAL.Contexts;
using sim2n.Models;
using sim2n.Utilities.Enums;
using sim2n.Utilities.Extentions;
using System.Collections.Generic;
using System.IO; 
using System.Linq;
using System.Threading.Tasks;

namespace sim2n.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PortfolioController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PortfolioController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<GetPortfolioVM> portfolioVMs = await _context.Portfolios
                .Where(p => !p.IsDeleted)
                .Select(p => new GetPortfolioVM
                {
                    Id = p.Id,
                    Image = p.Image,
                    Title = p.Title,
                    Category = p.Category
                }).ToListAsync();

            return View(portfolioVMs);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePortfolioVM createPortfolioVM)
        {
            if (!ModelState.IsValid) return View(createPortfolioVM);

            if (!createPortfolioVM.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError(nameof(createPortfolioVM.Photo), "File type is incorrect!");
                return View(createPortfolioVM);
            }

            if (!createPortfolioVM.Photo.CheckFileSize(FileSize.MB, 1))
            {
                ModelState.AddModelError(nameof(createPortfolioVM.Photo), "File size is incorrect!");
                return View(createPortfolioVM);
            }

            string targetPath = Path.Combine(_env.WebRootPath, "assets", "images");

            Portfolio portfolio = new()
            {
                Title = createPortfolioVM.Title,
                Category = createPortfolioVM.Category,
                Image = await createPortfolioVM.Photo.SaveFileAsync(targetPath)
            };

            await _context.Portfolios.AddAsync(portfolio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}