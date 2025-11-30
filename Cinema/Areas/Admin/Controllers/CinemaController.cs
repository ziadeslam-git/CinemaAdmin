using CinemaAdmin.DTOs;
using CinemaAdmin.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CinemaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================
        // INDEX
        // ============================
        public IActionResult Index()
        {
            var cinemas = _context.Cinemas
                .Select(c => c.Adapt<CinemaDto>())
                .ToList();

            return View(cinemas);
        }


        // ============================
        // CREATE (GET)
        // ============================
        public IActionResult Create()
        {
            return View();
        }


        // ============================
        // CREATE (POST)
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CinemaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            string imgPath = null;

            if (dto.ImageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/cinemas", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await dto.ImageFile.CopyToAsync(stream);

                imgPath = "/images/cinemas/" + fileName;
            }

            var cinema = new Cinema
            {
                Name = dto.Name,
                Image = imgPath
            };

            _context.Cinemas.Add(cinema);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // ============================
        // EDIT (GET)
        // ============================
        public IActionResult Edit(int id)
        {
            var cinema = _context.Cinemas.Find(id);
            if (cinema == null) return NotFound();

            var dto = new CinemaUpdateDto(
                cinema.CinemaId,
                cinema.Name,
                cinema.Image,  // ExistingImage
                null           // ImageFile
            );

            return View(dto);
        }



        // ============================
        // EDIT (POST)
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CinemaUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var cinema = await _context.Cinemas.FindAsync(dto.CinemaId);
            if (cinema == null) return NotFound();

            // Update name
            cinema.Name = dto.Name;

            // Update new image (optional)
            if (dto.ImageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/cinemas", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await dto.ImageFile.CopyToAsync(stream);

                cinema.Image = "/images/cinemas/" + fileName;
            }

            _context.Cinemas.Update(cinema);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // ============================
        // DELETE
        // ============================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var cinema = await _context.Cinemas.FindAsync(id);
            if (cinema == null) return NotFound();

            _context.Cinemas.Remove(cinema);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
