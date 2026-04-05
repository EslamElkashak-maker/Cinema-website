using Cinema_website.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;


namespace Cinema_website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _Context;
        public HomeController()
        {
            _Context = new ApplicationDbContext();
        }
        public IActionResult Index()
        {
            // movies 
            var movies = _Context.Movies.AsQueryable();

            //filters  movies 
            movies = movies.Include(m => m.Category);
            //pagination movies 
            movies = movies.Skip(0).Take(10);

            //Cateorices
            var categories = _Context.Categories.ToList();
            //solve 1
            Dictionary<string, int> categoriesWithTotal = new();

            foreach (var item in categories)
            {
                categoriesWithTotal.Add(item.Name, movies.Where(e => e.Category.Id == item.Id).Count());
            }
            //solve 2
            //var categoriesWithTotal = movies.GroupBy(e => e.Category.Name)
            //    .Select(e => new
            //    {
            //        e.Key,
            //        count = e.Count() 
            //    });

            return View(new MoviesWithCategoriesVM()
            {
                Movies = movies.AsEnumerable(),
                CategoriesWithTotal = categoriesWithTotal

            });

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public ViewResult Welcome()
        {
            return View("Welcome");
        }

    }
}