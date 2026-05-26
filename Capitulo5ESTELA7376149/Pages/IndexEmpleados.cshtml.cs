using Capitulo5ESTELA7376149.Data;
using Capitulo5ESTELA7376149.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo5ESTELA7376149.Pages
{
    public class IndexEmpleadosModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149Context _context;

        public IndexEmpleadosModel(Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        public IList<EmpleadosContables> EmpleadosContables { get; set; } = new List<EmpleadosContables>();

        public async Task OnGetAsync()
        {
            EmpleadosContables = await _context.EmpleadosContables.ToListAsync();
        }
    }
}
