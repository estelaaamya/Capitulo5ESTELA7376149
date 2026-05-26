using Capitulo5ESTELA7376149.Data;
using Capitulo5ESTELA7376149.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo5ESTELA7376149.Pages
{
    public class IndexClientesModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149Context _context;

        public IndexClientesModel(Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        public IList<Cliente> Cliente { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Cliente = await _context.Cliente.ToListAsync();
        }
    }
}
