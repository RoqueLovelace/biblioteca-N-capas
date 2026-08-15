using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DESAFIO_1.Web.Controllers
{
    public class CategoriaController(ICategoriaService service) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var categorias = await service.GetAllCategoriasAsync();
            return View(categorias);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaDto dto)
        {
            ModelState.Remove(nameof(dto.CategoriaID));

            if (ModelState.IsValid)
            {
                var result = await service.InsertCategoriaAsync(dto);
                if (result > 0) return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar la categoría en la base de datos.");
            }
            return View(dto);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await service.GetCategoriaByIdAsync(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoriaDto dto)
        {
            if (id != dto.CategoriaID) return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await service.UpdateCategoriaAsync(dto);
                if (result != null) return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await service.GetCategoriaByIdAsync(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await service.DeleteCategoriaAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}