// GeminiService.cs - FINAL AND COMPLETE VERSION

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Holoul.Hubs;
using Holoul.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

public class GeminiService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;
    private readonly IHubContext<SolutionHub> _hubContext;

    public GeminiService(IOptions<GeminiSettings> options, IHubContext<SolutionHub> hubContext)
    {
        _apiKey = options.Value.ApiKey ?? throw new ArgumentNullException("API key is missing in configuration.");
        _httpClient = new HttpClient();
        _hubContext = hubContext;
    }

    private async Task<string?> ConvertImageToBase64Async(IFormFile? image)
    {
        if (image == null || image.Length == 0)
        {
            return null;
        }

        using (var memoryStream = new MemoryStream())
        {
            await image.CopyToAsync(memoryStream);
            byte[] imageBytes = memoryStream.ToArray();
            string base64String = Convert.ToBase64String(imageBytes);
            return base64String;
        }
    }

    // --- METHOD SIGNATURE IS UPDATED to accept 'category' ---
    public async Task<List<ResponsePart>> GenerateTextAsync(string problemDescription, IFormFile? problemImage, string category)
    {
        string? imageBase64 = await ConvertImageToBase64Async(problemImage);

        // --- NEW LOGIC: Build the contextual prompt based on category and language ---
        bool isArabic = problemDescription.Any(c => c >= 0x0600 && c <= 0x06FF);
        string prompt;

        if (isArabic)
        {
            prompt = $"أنت خبير متخصص في فئة '{category}'. قم بحل المشكلة التالية للمستخدم خطوة بخطوة بطريقة واضحة وآمنة. لكل خطوة، قم بإنشاء صورة توضيحية. مشكلة المستخدم هي: \"{problemDescription}\"";
        }
        else
        {
            prompt = $"You are an expert specializing in the '{category}' category. Solve the following user's problem step-by-step in a clear and safe manner. For each step, generate an illustrative image. The user's problem is: \"{problemDescription}\"";
        }

        var partsList = new List<object>
        {
            new { text = prompt }
        };

        if (!string.IsNullOrEmpty(imageBase64) && problemImage != null)
        {
            partsList.Add(new
            {
                inline_data = new
                {
                    mime_type = problemImage.ContentType,
                    data = imageBase64
                }
            });

            partsList.Add(new { text = isArabic ? "يرجى أيضًا تحليل الصورة المرفقة لتحسين الحل." : "Please also analyze the provided image to refine the solution." });
        }

        var requestData = new
        {
            contents = new[]
            {
                new { parts = partsList.ToArray() }
            },
            generationConfig = new
            {
                responseModalities = new[] { "TEXT", "IMAGE" },
                temperature = 0.7
            }
        };

        var json = JsonSerializer.Serialize(requestData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Using your original model URL that supports image generation
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash-exp-image-generation:generateContent?key={_apiKey}";

        try
        {
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(responseBody);

            var parts = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")
                .EnumerateArray();

            var responseParts = new List<ResponsePart>();

            foreach (var part in parts)
            {
                if (part.TryGetProperty("text", out var textElement))
                {
                    var fullText = textElement.GetString();
                    if (!string.IsNullOrWhiteSpace(fullText))
                    {
                        foreach (var chunk in SplitBySentences(fullText))
                        {
                            await _hubContext.Clients.All.SendAsync("ReceiveMessage", chunk);
                            await Task.Delay(500);
                        }
                        responseParts.Add(new ResponsePart { Type = "text", Content = fullText });
                    }
                }
                else if (part.TryGetProperty("inlineData", out var imageElement))
                {
                    var imageData = imageElement.GetProperty("data").GetString();
                    var mimeType = imageElement.GetProperty("mimeType").GetString();

                    if (imageData != null && mimeType != null)
                    {
                        string formattedImageData = $"data:{mimeType};base64,{imageData}";
                        responseParts.Add(new ResponsePart { Type = "image", Content = formattedImageData });
                    }
                }
            }

            return responseParts.Count > 0 ? responseParts : new List<ResponsePart> { new ResponsePart { Type = "text", Content = "No content" } };
        }
        catch (HttpRequestException ex)
        {
            return new List<ResponsePart> { new ResponsePart { Type = "text", Content = $"HTTP Error: {ex.Message}" } };
        }
        catch (JsonException ex)
        {
            return new List<ResponsePart> { new ResponsePart { Type = "text", Content = $"Parsing Error: {ex.Message}" } };
        }
    }

    private IEnumerable<string> SplitBySentences(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return Enumerable.Empty<string>();
        }

        return text.Split(new[] { ". ", "? ", "! " }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(s => s.Trim() + ".");
    }
}