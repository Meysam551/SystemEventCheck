
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SEC.Domain.Contracts;
using SEC.Domain.Entities;
using SEC.Shred.Dtos;
using SEC.Shred.Models;

namespace SEC.Infrastructure.Repositories;

public class PhiApiService : IPhiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PhiApiService> _logger;
    private readonly PhiSettings _settings;

    public PhiApiService(HttpClient httpClient, ILogger<PhiApiService> logger, IOptions<PhiSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<EventAnalysisResultDto> AnalyzeSystemEventAsync(SystemEvent systemEvent)
    {
        try
        {
            _logger.LogDebug("Analyzing system event with Phi API: {EventType}", systemEvent.EventType);

            var prompt = CreateAnalysisPrompt(systemEvent);
            var phiResponse = await GenerateWithPhiApiAsync(prompt);
            var result = ParsePhiResponse(phiResponse, systemEvent);

            _logger.LogInformation("Successfully analyzed event {EventId} via API", systemEvent.Id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing system event {EventId} via API", systemEvent.Id);
            return CreateFallbackAnalysis(systemEvent);
        }
    }

    private async Task<string> GenerateWithPhiApiAsync(string prompt)
    {
        var request = new
        {
            model = _settings.ModelVersion,
            prompt = prompt,
            max_tokens = _settings.MaxTokens,
            temperature = _settings.Temperature,
            top_p = 0.9,
            repetition_penalty = 1.1
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // اگر از Hugging Face Inference API استفاده می‌کنید:
        var response = await _httpClient.PostAsync("https://api-inference.huggingface.co/models/microsoft/phi-2", content);

        // یا اگر سرویس داخلی دارید:
        // var response = await _httpClient.PostAsync("http://localhost:5000/generate", content);

        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<PhiApiResponse>(responseJson);

        return result?.GeneratedText ?? "پاسخ دریافت نشد";
    }

    public async Task<List<EventAnalysisResultDto>> AnalyzeBatchEventsAsync(List<SystemEvent> events)
    {
        var tasks = events.Select(AnalyzeSystemEventAsync);
        var results = await Task.WhenAll(tasks);
        return results.ToList();
    }

    public async Task<string> GenerateUserFriendlyExplanationAsync(string rawEventMessage)
    {
        var prompt = $"""
            این پیام خطای سیستم را به زبان ساده و کاربرپسند فارسی توضیح ده:
            
            پیام خطا: {rawEventMessage}
            
            توضیح ساده برای کاربر نهایی:
            """;

        return await GenerateWithPhiApiAsync(prompt);
    }

    // سایر متدها مانند قبل...
    private string CreateAnalysisPrompt(SystemEvent systemEvent)
    {
        // مشابه پیاده‌سازی قبلی
        var urgencyLevel = systemEvent.Level switch
        {
            EventLevel.Critical => "بسیار فوری",
            EventLevel.Error => "فوری",
            EventLevel.Warning => "هشدار",
            _ => "اطلاعی"
        };

        return $"""
            شما یک متخصص سیستم و شبکه هستید. رویداد زیر را تحلیل کنید:

            🎯 **مشخصات رویداد:**
            - نوع: {systemEvent.EventType}
            - منبع: {systemEvent.Source}
            - سطح: {urgencyLevel}
            - زمان: {systemEvent.OccurredAt:yyyy/MM/dd HH:mm}
            
            📋 **پیام اصلی:**
            {systemEvent.RawMessage}

            📝 **لطفاً به زبان ساده فارسی تحلیل کنید:**
            ۱. **مشکل چیست؟** (توضیح مختصر و واضح)
            ۲. **تأثیر روی سیستم:** (چه بخش‌هایی تحت تأثیر قرار می‌گیرند)
            ۳. **اقدامات فوری:** (چه کارهایی باید فوراً انجام شود)
            ۴. **راه‌حل بلندمدت:** (چگونه از تکرار جلوگیری کنیم)
            ۵. **سطح فوریت:** (عدد بین ۱ تا ۵، که ۵ بالاترین است)

            پاسخ:
            """;
    }

    private EventAnalysisResultDto ParsePhiResponse(string phiResponse, SystemEvent systemEvent)
    {
        // پیاده‌سازی مشابه قبل برای پارس کردن پاسخ
        return new EventAnalysisResultDto
        {
            UserFriendlyExplanation = ExtractExplanation(phiResponse),
            SuggestedAction = ExtractSuggestedAction(phiResponse),
            Priority = ExtractPriority(phiResponse),
            Category = CategorizeEvent(systemEvent),
            Summary = ExtractSummary(phiResponse),
            Keywords = ExtractKeywords(phiResponse),
            TechnicalDetails = ExtractTechnicalDetails(systemEvent),
            AnalysisConfidence = "High",
            AnalyzedAt = DateTime.UtcNow
        };
    }

    // متدهای کمکی برای پارس کردن...
    private string ExtractExplanation(string response)
    {
        if (response.Contains("مشکل چیست؟"))
        {
            var start = response.IndexOf("مشکل چیست؟") + "مشکل چیست؟".Length;
            var end = response.IndexOf("تأثیر روی سیستم:");
            if (end > start)
                return response.Substring(start, end - start).Trim();
        }
        return response.Length > 200 ? response.Substring(0, 200) + "..." : response;
    }

    private string ExtractSuggestedAction(string response)
    {
        var actions = new List<string>();

        if (response.Contains("اقدامات فوری:"))
            actions.Add(ExtractSection(response, "اقدامات فوری:", "راه‌حل بلندمدت:"));

        if (response.Contains("راه‌حل بلندمدت:"))
            actions.Add(ExtractSection(response, "راه‌حل بلندمدت:", "سطح فوریت:"));

        return string.Join("\n", actions.Where(a => !string.IsNullOrEmpty(a)));
    }

    private int ExtractPriority(string response)
    {
        var priorityMatch = System.Text.RegularExpressions.Regex.Match(response, @"سطح فوریت:\s*(\d)");
        if (priorityMatch.Success && int.TryParse(priorityMatch.Groups[1].Value, out var priority))
            return Math.Clamp(priority, 1, 5);

        return 3; // Default medium priority
    }

    private string ExtractSection(string response, string startMarker, string endMarker)
    {
        var startIndex = response.IndexOf(startMarker);
        if (startIndex == -1) return string.Empty;

        startIndex += startMarker.Length;
        var endIndex = response.IndexOf(endMarker, startIndex);

        if (endIndex == -1)
            endIndex = response.Length;

        return response.Substring(startIndex, endIndex - startIndex).Trim();
    }

    private string CategorizeEvent(SystemEvent systemEvent)
    {
        return systemEvent.EventType.ToLower() switch
        {
            var type when type.Contains("security") || type.Contains("امنیت") => "Security",
            var type when type.Contains("performance") || type.Contains("عملکرد") => "Performance",
            var type when type.Contains("network") || type.Contains("شبکه") => "Network",
            var type when type.Contains("database") || type.Contains("پایگاه داده") => "Database",
            _ => "System"
        };
    }

    private string ExtractSummary(string response)
    {
        var sentences = response.Split('.', '!', '?')
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Take(2)
            .ToArray();

        return string.Join(". ", sentences) + ".";
    }

    private string[] ExtractKeywords(string response)
    {
        var keywords = new[] { "خطا", "مشکل", "سیستم", "شبکه", "امنیت", "عملکرد", "پایگاه داده" };
        return keywords.Where(k => response.Contains(k)).ToArray();
    }

    private Dictionary<string, string> ExtractTechnicalDetails(SystemEvent systemEvent)
    {
        return new Dictionary<string, string>
        {
            ["EventType"] = systemEvent.EventType,
            ["Source"] = systemEvent.Source,
            ["Level"] = systemEvent.Level.ToString(),
            ["AnalysisMethod"] = "Phi-API"
        };
    }

    private EventAnalysisResultDto CreateFallbackAnalysis(SystemEvent systemEvent)
    {
        return new EventAnalysisResultDto
        {
            UserFriendlyExplanation = "در حال حاضر سرویس تحلیل هوشمند در دسترس نیست.",
            SuggestedAction = "لطفاً با پشتیبانی فنی تماس بگیرید.",
            Priority = 3,
            Category = "General",
            Summary = "نیاز به بررسی دستی",
            AnalysisConfidence = "Low",
            AnalyzedAt = DateTime.UtcNow
        };
    }
}

// مدل برای پاسخ API
public class PhiApiResponse
{
    public string GeneratedText { get; set; } = string.Empty;
}