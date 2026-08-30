using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace P1_EventEase.Services
{
    // (Troelsen and Japikse, 2022)
    public interface IBlobStorageService
    {
        Task<string> UploadVenueImageAsync(IFormFile file, string venueName);
        Task<string> GetImageUrlAsync(string blobName);
        Task<bool> DeleteImageAsync(string imageUrl);
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.