using Azure.Storage.Blobs;
using Lab6.Data;
using Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Pages.Predictions
{
    public class DeleteModel : PageModel
    {
        private readonly PredictionDataContext _context;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string earthContainerName = "earthimages";
        private readonly string computerContainerName = "computerimages";

        public DeleteModel(PredictionDataContext context, BlobServiceClient blobServiceClient)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
        }

        [BindProperty]
        public Prediction Prediction { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Prediction = await _context.Predictions.FirstOrDefaultAsync(p => p.PredictionId == id);
            if (Prediction == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var prediction = await _context.Predictions.FindAsync(id);
            if (prediction == null) return NotFound();

            string containerName = prediction.Question == Question.Earth ? earthContainerName : computerContainerName;
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(prediction.FileName);
            await blobClient.DeleteIfExistsAsync();

            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
