using eCommerce.Data.Services;
using eTickes.Data;
using eTickes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Controllers
{
    public class ActorController : Controller
    {
        private readonly IAcctorService service;

        public ActorController(IAcctorService service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            var data = await service.GetAll();
            return View(data);
        }

        //Get requist
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Important for security
        public async Task<IActionResult> Create([Bind("Pictutre,Name,Bio,BornDate")] Actor actor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(actor);
                }

                service.Add(actor);
                TempData["SuccessMessage"] = "Actor added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error (ex)
                ModelState.AddModelError("", "An error occurred while saving. Please try again.");
                return View(actor);
            }
        }

    }
}
