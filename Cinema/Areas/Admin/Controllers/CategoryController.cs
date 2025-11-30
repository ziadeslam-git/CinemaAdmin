using CinemaAdmin.DTOs;
using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaAdmin.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class CategoryController : Controller
    {
        private readonly IGenericRepository<Category> _repo;
        private readonly IValidator<CategoryCreateDto> _createValidator;
        private readonly IValidator<CategoryUpdateDto> _updateValidator;

        public CategoryController(
            IGenericRepository<Category> repo,
            IValidator<CategoryCreateDto> createValidator,
            IValidator<CategoryUpdateDto> updateValidator)
        {
            _repo = repo;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _repo.GetAllAsync();
            var dto = items.Select(c => c.Adapt<CategoryDto>());
            return View(dto);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            var validation = await _createValidator.ValidateAsync(dto);
            if (!validation.IsValid)
            {
                validation.AddToModelState(ModelState, null);
                return View(dto);
            }

            var entity = dto.Adapt<Category>();
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            var vm = item.Adapt<CategoryUpdateDto>();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryUpdateDto dto)
        {
            var validation = await _updateValidator.ValidateAsync(dto);
            if (!validation.IsValid)
            {
                validation.AddToModelState(ModelState, null);
                return View(dto);
            }

            var entity = await _repo.GetByIdAsync(dto.CategoryId);
            if (entity == null) return NotFound();

            entity.Name = dto.Name;
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            _repo.Delete(entity);
            await _repo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

}
