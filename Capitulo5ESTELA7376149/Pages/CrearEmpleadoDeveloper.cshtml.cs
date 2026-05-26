using Capitulo5ESTELA7376149.Data;
using Capitulo5ESTELA7376149.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo5ESTELA7376149.Pages
{
    public class CrearEmpleadoDeveloperModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149Context _context;

        public CrearEmpleadoDeveloperModel(Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        [BindProperty]
        public EmpleadoDeveloper EmpleadoDeveloper { get; set; } = new EmpleadoDeveloper();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Clear();
            _context.EmpleadoDeveloper.Add(EmpleadoDeveloper);
            await _context.SaveChangesAsync();
            return RedirectToPage("/IndexDevelopers");
        }
    }
}
