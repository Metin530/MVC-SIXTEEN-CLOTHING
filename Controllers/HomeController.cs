using Microsoft.AspNetCore.Mvc;
using MVC_SIXTEEN_CLOTHING.ViewModels;
using System;
using MVC_SIXTEEN_CLOTHING.DAL;
using Microsoft.EntityFrameworkCore;
using MVC_SIXTEEN_CLOTHING.Models;
namespace MVC_SIXTEEN_CLOTHING.Controllers

{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;


        public HomeController(
            ILogger<HomeController> logger,
            AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            HomeVM vm = new HomeVM()
            {
                Products = await _context.Products.ToListAsync()
            };
            return View(vm);
        }
    }
}
