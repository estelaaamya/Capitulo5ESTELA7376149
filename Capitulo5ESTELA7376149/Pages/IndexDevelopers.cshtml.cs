using Capitulo5ESTELA7376149.Data;
using Capitulo5ESTELA7376149.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo5ESTELA7376149.Pages
{
    public class IndexDevelopersModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149Context _context;

        public IndexDevelopersModel(Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        public IList<EmpleadoDeveloper> EmpleadosDeveloper { get; set; } = new List<EmpleadoDeveloper>();

        public async Task OnGetAsync()
        {
            EmpleadosDeveloper = await _context.EmpleadoDeveloper.ToListAsync();
        }
    }
}
