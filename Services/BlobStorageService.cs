using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace P1_EventEase.Services
{
    // (Troelsen and Japikse, 2022)
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;
        private readonly ILogger<BlobStorageService> _logger;

        // (Troelsen and Japikse, 2022)
        public BlobStorageService(IConfiguration configuration, ILogger<BlobStorageService> logger)
        {
            _logger = logger;
            var connectionString = configuration.GetConnectionString("AzureStorage");
            var containerName = configuration["AzureStorageConfig:ImageContainer"] ?? "venue-images";
            var blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<string> UploadVenueImageAsync(IFormFile file, string venueName)
        {
            if (file == null || file.Length == 0)
                return null;

            try
            {
                string cleanName = venueName.Replace(" ", "_").Replace("/", "_");
                string extension = Path.GetExtension(file.FileName);
                string blobName = $"{cleanName}_{Guid.NewGuid()}{extension}";
                var blobClient = _containerClient.GetBlobClient(blobName);

                using (var stream = file.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, new BlobHttpHeaders
                    {
                        ContentType = file.ContentType
                    });
                }

                _logger.LogInformation("Uploaded image: {BlobName}", blobName);
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image");
                return null;
            }
        }

        // (Troelsen and Japikse, 2022)
        public Task<string> GetImageUrlAsync(string blobName)
        {
            var blobClient = _containerClient.GetBlobClient(blobName);
            return Task.FromResult(blobClient.Uri.ToString());
        }

        // (Troelsen and Japikse, 2022)
        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;

            try
            {
                var uri = new Uri(imageUrl);
                var blobName = uri.Segments[uri.Segments.Length - 1];
                var blobClient = _containerClient.GetBlobClient(blobName);
                return await blobClient.DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image");
                return false;
            }
        }
    }
}
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.