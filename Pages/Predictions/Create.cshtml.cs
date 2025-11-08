using System.ComponentModel.DataAnnotations;
using Azure.Storage.Blobs;
using Lab6.Data;
using Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab6.Pages.Predictions
{
    public class CreateModel : PageModel
    {
        private readonly PredictionDataContext _context;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string earthContainerName = "earthimages";
        private readonly string computerContainerName = "computerimages";

        public CreateModel(PredictionDataContext context, BlobServiceClient blobServiceClient)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
        }

        [BindProperty]
        public Prediction Prediction { get; set; }

        [BindProperty]
        [Required]
        public IFormFile Upload { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Upload != null && Upload.Length > 0)
            {
                string containerName = Prediction.Question == Question.Earth ? earthContainerName : computerContainerName;
                var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync();

                var blobClient = containerClient.GetBlobClient(Upload.FileName);
                using (var stream = Upload.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, overwrite: true);
                }

                Prediction.FileName = Upload.FileName;
                Prediction.Url = blobClient.Uri.ToString();
            }

            _context.Predictions.Add(Prediction);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
