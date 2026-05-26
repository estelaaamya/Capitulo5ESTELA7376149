using Capitulo5ESTELA7376149.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo5ESTELA7376149.Pages
{
    public class CrearClienteModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149.Data.Capitulo5ESTELA7376149Context _context;

        public CrearClienteModel(Capitulo5ESTELA7376149.Data.Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Cliente.Add(Cliente);
            await _context.SaveChangesAsync();

            return RedirectToPage("/IndexClientes");
        }
    }
}
