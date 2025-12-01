using CinemaAdmin.DTOs;
using CinemaAdmin.ViewModels;
using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;
using CinemaAdmin.Services;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class MovieController : Controller
    {
        private readonly IMovieRepository _movieRepo;
        private readonly IGenericRepository<MovieImage> _movieImageRepo;
        private readonly IGenericRepository<MovieActor> _movieActorRepo;
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IGenericRepository<Cinema> _cinemaRepo;
        private readonly IGenericRepository<Actor> _actorRepo;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _ctx; // optional for transactions

        public MovieController(
            IMovieRepository movieRepo,
            IGenericRepository<MovieImage> movieImageRepo,
            IGenericRepository<MovieActor> movieActorRepo,
            IGenericRepository<Category> categoryRepo,
            IGenericRepository<Cinema> cinemaRepo,
            IGenericRepository<Actor> actorRepo,
            IFileService fileService,
            ApplicationDbContext ctx)
        {
            _movieRepo = movieRepo;
            _movieImageRepo = movieImageRepo;
            _movieActorRepo = movieActorRepo;
            _categoryRepo = categoryRepo;
            _cinemaRepo = cinemaRepo;
            _actorRepo = actorRepo;
            _fileService = fileService;
            _ctx = ctx;
        }

        // INDEX
        public async Task<IActionResult> Index(int page = 1)
        {
            var movies = await _movieRepo.GetPagedAsync(page, 20);
            var vm = movies.Select(m => new MovieDto
            {
                MovieId = m.MovieId,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                Status = m.Status,
                DateTime = m.DateTime,
                MainImage = m.MainImage,
                CategoryId = m.CategoryId,
                CategoryName = m.Category?.Name, // Populate Name
                CinemaId = m.CinemaId,
                CinemaName = m.Cinema?.Name,     // Populate Name
                SubImages = m.MovieImages.Select(mi => mi.ImagePath),
                ActorIds = m.MovieActors.Select(ma => ma.ActorId)
            });

            return View(vm);
        }

        // CREATE GET
        public async Task<IActionResult> Create()
        {
            var vm = new MovieCreateVM();
            await PopulateSelects(vm);
            return View(vm);
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelects(vm);
                return View(vm);
            }

            // Transaction to keep consistency
            using var tx = await _ctx.Database.BeginTransactionAsync();

            var movie = new Movie
            {
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Status = vm.Status,
                DateTime = vm.DateTime,
                CategoryId = vm.CategoryId,
                CinemaId = vm.CinemaId
            };

            if (vm.MainImageFile != null)
            {
                movie.MainImage = await _fileService.SaveFileAsync(vm.MainImageFile, "movies");
            }

            await _movieRepo.AddAsync(movie);
            await _movieRepo.SaveChangesAsync();

            // Sub images
            if (vm.SubImageFiles != null && vm.SubImageFiles.Count > 0)
            {
                foreach (var f in vm.SubImageFiles.Where(x => x != null))
                {
                    var p = await _fileService.SaveFileAsync(f, "movies");
                    await _movieImageRepo.AddAsync(new MovieImage { MovieId = movie.MovieId, ImagePath = p });
                }
                await _movieImageRepo.SaveChangesAsync();
            }

            // Actors relation
            if (vm.ActorIds != null && vm.ActorIds.Count > 0)
            {
                foreach (var aid in vm.ActorIds)
                {
                    await _movieActorRepo.AddAsync(new MovieActor { MovieId = movie.MovieId, ActorId = aid });
                }
                await _movieActorRepo.SaveChangesAsync();
            }

            await tx.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieRepo.GetWithDetailsAsync(id);
            if (movie == null) return NotFound();

            var vm = new MovieUpdateVM
            {
                MovieId = movie.MovieId,
                Name = movie.Name,
                Description = movie.Description,
                Price = movie.Price,
                Status = movie.Status,
                DateTime = movie.DateTime,
                ExistingMainImage = movie.MainImage,
                CategoryId = movie.CategoryId,
                CinemaId = movie.CinemaId,
                ActorIds = movie.MovieActors.Select(ma => ma.ActorId).ToList()
            };

            await PopulateSelects(vm);
            ViewBag.SubImages = movie.MovieImages.Select(mi => mi.ImagePath).ToList();
            return View(vm);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovieUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelects(vm);
                return View(vm);
            }

            using var tx = await _ctx.Database.BeginTransactionAsync();

            var movie = await _movieRepo.GetWithDetailsAsync(vm.MovieId);
            if (movie == null) return NotFound();

            movie.Name = vm.Name;
            movie.Description = vm.Description;
            movie.Price = vm.Price;
            movie.Status = vm.Status;
            movie.DateTime = vm.DateTime;
            movie.CategoryId = vm.CategoryId;
            movie.CinemaId = vm.CinemaId;

            if (vm.MainImageFile != null)
            {
                await _fileService.DeleteFileAsync(movie.MainImage ?? string.Empty);
                movie.MainImage = await _fileService.SaveFileAsync(vm.MainImageFile, "movies");
            }

            _movieRepo.Update(movie);
            await _movieRepo.SaveChangesAsync();

            // Add new sub-images if any
            if (vm.SubImageFiles != null && vm.SubImageFiles.Count > 0)
            {
                foreach (var f in vm.SubImageFiles)
                {
                    var p = await _fileService.SaveFileAsync(f, "movies");
                    await _movieImageRepo.AddAsync(new MovieImage { MovieId = movie.MovieId, ImagePath = p });
                }
                await _movieImageRepo.SaveChangesAsync();
            }

            // Update actors: simple approach: remove existing then add new
            var existing = _ctx.MovieActors.Where(ma => ma.MovieId == movie.MovieId);
            _ctx.MovieActors.RemoveRange(existing);
            await _ctx.SaveChangesAsync();

            if (vm.ActorIds != null && vm.ActorIds.Count > 0)
            {
                foreach (var aid in vm.ActorIds)
                {
                    await _movieActorRepo.AddAsync(new MovieActor { MovieId = movie.MovieId, ActorId = aid });
                }
                await _movieActorRepo.SaveChangesAsync();
            }

            await tx.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieRepo.GetWithDetailsAsync(id);
            if (movie == null) return NotFound();

            // delete files
            if (!string.IsNullOrEmpty(movie.MainImage))
                await _fileService.DeleteFileAsync(movie.MainImage);

            foreach (var mi in movie.MovieImages)
                await _fileService.DeleteFileAsync(mi.ImagePath);

            // remove related rows and movie
            _ctx.MovieImages.RemoveRange(movie.MovieImages);
            _ctx.MovieActors.RemoveRange(movie.MovieActors);
            _ctx.Movies.Remove(movie);
            await _ctx.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateSelects(dynamic vm)
        {
            vm.Categories = new SelectList(await _categoryRepo.GetAllAsync(), "CategoryId", "Name");
            vm.Cinemas = new SelectList(await _cinemaRepo.GetAllAsync(), "CinemaId", "Name");
            vm.Actors = new MultiSelectList(await _actorRepo.GetAllAsync(), "ActorId", "Name");
        }
    }
}
