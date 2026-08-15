using DESAFIO_1.BL.Interfaces;
using DESAFIO_1.Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DESAFIO_1.Web.Controllers
{
    public class AutorController(IAutorService service) : Controller
    {
        // GET: Autor
        public async Task<IActionResult> Index()
        {
            var autores = await service.GetAllAutoresAsync();
            return View(autores);
        }

        // GET: Autor/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Autor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AutorDto dto)
        {
            ModelState.Remove(nameof(dto.AutorID));

            if (ModelState.IsValid)
            {
                var result = await service.InsertAutorAsync(dto);
                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el autor en la base de datos.");
            }
            return View(dto);
        }

        // GET: Autor/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var autor = await service.GetAutorByIdAsync(id);
            if (autor == null) return NotFound();
            return View(autor);
        }

        // POST: Autor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AutorDto dto)
        {
            if (id != dto.AutorID) return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await service.UpdateAutorAsync(dto);
                if (result != null)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el autor.");
            }
            return View(dto);
        }

        // GET: Autor/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var autor = await service.GetAutorByIdAsync(id);
            if (autor == null) return NotFound();
            return View(autor);
        }

        // POST: Autor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await service.DeleteAutorAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}