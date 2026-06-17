using Microsoft.AspNetCore.Mvc;
using PKCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace PKCatalog.Controllers
{
    public class PKClassController : Controller
    {
        private readonly PKContext _context;

        public PKClassController(PKContext context)
        {
            _context = context;
        }

        // LIST all classes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Classes.ToListAsync());
        }

        // ADD/EDIT - GET
        public IActionResult AddEdit(int? id)
        {
            if (id == null)
                return View(new PKClass());
            return View(_context.Classes.Find(id));
        }

        // ADD/EDIT - POST
        [HttpPost]
        public async Task<IActionResult> AddEdit(PKClass pkClass)
        {
            if (ModelState.IsValid)
            {
                if (pkClass.CourseId == 0)
                    _context.Classes.Add(pkClass);
                else
                    _context.Classes.Update(pkClass);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(pkClass);
        }

        // DELETE - GET (confirm page)
        public IActionResult Delete(int id)
        {
            return View(_context.Classes.Find(id));
        }

        // DELETE - POST (confirmed)
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pkClass = await _context.Classes.FindAsync(id);
            _context.Classes.Remove(pkClass!);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}





