using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Capitulo5ESTELA7376149.Data;
using Capitulo5ESTELA7376149.Models;

namespace Capitulo5ESTELA7376149.Pages
{
    public class IndexOficinasModel : PageModel
    {
        private readonly Capitulo5ESTELA7376149.Data.Capitulo5ESTELA7376149Context _context;

        public IndexOficinasModel(Capitulo5ESTELA7376149.Data.Capitulo5ESTELA7376149Context context)
        {
            _context = context;
        }

        public IList<Oficina> Oficina { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Oficina = await _context.Oficina.ToListAsync();
        }
    }
}
