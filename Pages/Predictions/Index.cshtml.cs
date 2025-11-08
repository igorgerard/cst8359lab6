using Lab6.Data;
using Lab6.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Pages.Predictions
{
    public class IndexModel : PageModel
    {
        private readonly PredictionDataContext _context;

        public IndexModel(PredictionDataContext context)
        {
            _context = context;
        }

        public IList<Prediction> Predictions { get; set; }

        public async Task OnGetAsync()
        {
            Predictions = await _context.Predictions.ToListAsync();
        }
    }
}
