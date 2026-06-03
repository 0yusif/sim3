using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sim2n.DAL.Contexts;
using sim2n.Models;
using sim2n.ViewModels;

namespace sim2n.Controllers
{
    public class HomeController : Controller
    {

        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List <Portfolio> porfolios = await _context.Portfolios.Where(p => !p.IsDeleted).ToListAsync();

            HomeVM homeVM = new()
            {
                Portfolios = porfolios
            };

            return View(homeVM);
        }

      

     
    }
}
