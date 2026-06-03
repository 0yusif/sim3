using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "Admin,Moderator")]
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

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            Portfolio? portfolio = await _context.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
            if (portfolio is null) return NotFound();
            UpdatePortfolioVM updatePortfolioVM = new()
            {
                Title = portfolio.Title,
                Category = portfolio.Category,
                Image = portfolio.Image
            };
            return View(updatePortfolioVM);

        }
        [HttpPost]


        public async Task<IActionResult> Update(int? id, UpdatePortfolioVM updatePortfolioVM)
        {
            if (id is null) return BadRequest();
            Portfolio portfolio = await _context.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
            if (portfolio is null) return NotFound();
            if (!ModelState.IsValid) return View(updatePortfolioVM);
            if (updatePortfolioVM.Photo is not null)
            {
                if (!updatePortfolioVM.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError(nameof(updatePortfolioVM.Photo), "File type is incorrect!");
                    return View(updatePortfolioVM);
                }
                if (!updatePortfolioVM.Photo.CheckFileSize(FileSize.MB, 1))
                {
                    ModelState.AddModelError(nameof(updatePortfolioVM.Photo), "File size is incorrect!");
                    return View(updatePortfolioVM);
                }
                string fileName = await updatePortfolioVM.Photo.SaveFileAsync(_env.WebRootPath, "assets/images");
                updatePortfolioVM.Image.DeleteFile(_env.WebRootPath, "assets/images");
                portfolio.Image = fileName;
            }
            portfolio.Title = updatePortfolioVM.Title;
            portfolio.Category = updatePortfolioVM.Category;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            Portfolio portfolio = await _context.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
            if (portfolio is null) return NotFound();
            DetailPortfolioVM detailPortfolioVM = new()
            {
                Title = portfolio.Title,
                Category = portfolio.Category,
                Image = portfolio.Image
            };
            return View(detailPortfolioVM);

        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            Portfolio portfolio = await _context.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
            if (portfolio is null) return NotFound();

            portfolio.Image.DeleteFile(_env.WebRootPath, "assets/images");
            _context.Portfolios.Remove(portfolio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}