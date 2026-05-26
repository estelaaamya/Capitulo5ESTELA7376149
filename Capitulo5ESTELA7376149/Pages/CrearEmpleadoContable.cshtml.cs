using Capitulo5ESTELA7376149.Data;
using Capitulo5ESTELA7376149.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo5ESTELA7376149.Pages
{
    public class CrearEmpleadoContableModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149Context _context;

        public CrearEmpleadoContableModel(Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        [BindProperty]
        public EmpleadosContables EmpleadosContables { get; set; } = new EmpleadosContables();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Clear();
            _context.EmpleadosContables.Add(EmpleadosContables);
            await _context.SaveChangesAsync();
            return RedirectToPage("/IndexEmpleados");
        }
    }
}
