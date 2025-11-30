using CinemaAdmin.DTOs;
using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;
using CinemaAdmin.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class ActorController : Controller
    {
        private readonly IGenericRepository<Actor> _repo;
        private readonly IFileService _fileService;
        private readonly IValidator<ActorCreateDto> _createValidator;
        private readonly IValidator<ActorUpdateDto> _updateValidator;

        public ActorController(IGenericRepository<Actor> repo, IFileService fileService,
            IValidator<ActorCreateDto> createValidator, IValidator<ActorUpdateDto> updateValidator)
        {
            _repo = repo; _fileService = fileService;
            _createValidator = createValidator; _updateValidator = updateValidator;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _repo.GetAllAsync();
            return View(items.Select(a => a.Adapt<ActorDto>()));
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ActorCreateDto dto)
        {
            var val = await _createValidator.ValidateAsync(dto);
            if (!val.IsValid) { val.AddToModelState(ModelState, null); return View(dto); }

            var entity = new Actor { Name = dto.Name };
            if (dto.ImageFile != null) entity.Image = await _fileService.SaveFileAsync(dto.ImageFile, "actors");

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            var vm = new ActorUpdateDto
            {
                ActorId = item.ActorId,
                Name = item.Name,
                ImageFile = null
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ActorUpdateDto dto)
        {
            var val = await _updateValidator.ValidateAsync(dto);
            if (!val.IsValid) { val.AddToModelState(ModelState, null); return View(dto); }

            var entity = await _repo.GetByIdAsync(dto.ActorId);
            if (entity == null) return NotFound();

            entity.Name = dto.Name;
            if (dto.ImageFile != null)
            {
                await _fileService.DeleteFileAsync(entity.Image ?? string.Empty);
                entity.Image = await _fileService.SaveFileAsync(dto.ImageFile, "actors");
            }
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            await _fileService.DeleteFileAsync(entity.Image ?? string.Empty);
            _repo.Delete(entity);
            await _repo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

}
