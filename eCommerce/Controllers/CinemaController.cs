using eCommerce.Data.Services;
using eTickes.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Controllers
{
    public class CinemaController : Controller
    {
        private readonly ICinemasService service;

        public CinemaController(ICinemasService service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            var data = await service.GetAll();
            return View(data);
        }
    }
}
