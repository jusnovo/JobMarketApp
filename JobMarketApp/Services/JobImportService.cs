using JobMarketApp.Data;
using JobMarketApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace JobMarketApp.Services
{
    public class JobImportService
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;

        private readonly string[] techKeywords = new[]
        {
            "C#", "Java", "Python", "SQL", "JavaScript", "TypeScript", ".NET", "AWS", "Azure", "GCP",
            "React", "Node", "Docker", "Kubernetes", "PHP", "Ruby", "Scala", "PowerBI", "C++"
        };

        public JobImportService(ApplicationDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        private string StripHtml(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            return Regex.Replace(input, "<.*?>", "");
        }

        private JobLevel DetermineLevel(string title)
        {
            if (string.IsNullOrEmpty(title)) return JobLevel.Mid;

            string lower = title.ToLower();

            if (lower.Contains("head") || lower.Contains("director"))
            {
                return JobLevel.Head;
            }

            if (lower.Contains("lead"))
            {
                return JobLevel.Lead;
            }

            if (lower.Contains("senior") || lower.Contains("sr."))
            {
                return JobLevel.Senior;
            }

            if (lower.Contains("junior") || lower.Contains("jr.") || lower.Contains("graduate"))
            {
                return JobLevel.Junior;
            }

            if (lower.Contains("trainee") || lower.Contains("apprentice") || lower.Contains("intern"))
            {
                return JobLevel.Trainee;
            }

            return JobLevel.Mid;
        }

        private (decimal? min, decimal? max) ExtractSalary(string description, double? apiMin, double? apiMax)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return((decimal?)apiMin, (decimal?)apiMax);
            }

            string clean = StripHtml(description)
                .ToLower()
                .Replace("£", "")
                .Replace(",", "")
                .Replace("k", "000");

            var rangeMatch = Regex.Match(clean, @"(\d{2,6})\s*[-–to]+\s*(\d{2,6})");

            if (rangeMatch.Success)
            {
                if (decimal.TryParse(rangeMatch.Groups[1].Value, out decimal min) &&
                    decimal.TryParse(rangeMatch.Groups[2].Value, out decimal max))
                {
                    return (min, max);
                }
            }

            return (apiMin.HasValue ? (decimal?)apiMin : null, apiMax.HasValue ? (decimal?)apiMax : null);
        }

        private List<string> ExtractTechnologies(string description)
        {
            var found = new List<string>();
            if (string.IsNullOrWhiteSpace(description))
            {
                return found;
            }

            string clean = StripHtml(description).ToLower(); 

            foreach (var keyword in techKeywords)
            {
                if (clean.Contains(keyword.ToLower()))
                {
                    found.Add(keyword);
                }
            }
            return found.Distinct().ToList();
        }


        public async Task ImportAsync()
        {
            // Adzuna API credentials are not included in the repository.
            // Provide your own API keys to enable job import.
            string appId = "";
            string appKey = "";

            string url = $"https://api.adzuna.com/v1/api/jobs/gb/search/1?app_id={appId}&app_key={appKey}&results_per_page=20&where=London&category=it-jobs";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode) return;

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var json = System.Text.Encoding.UTF8.GetString(bytes);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<AdzunaResponse>(json, options);

            if (data == null || data.Results == null) return;

            foreach (var item in data.Results)
            {
                var company = await _context.Companies.FirstOrDefaultAsync(c => c.Name == item.Company.Display_Name);

                if (company == null)
                {
                    company = new Company { Name = item.Company.Display_Name };
                    _context.Companies.Add(company);
                    await _context.SaveChangesAsync();
                }

                bool exists = await _context.JobOffers.AnyAsync(j => j.Title == item.Title && j.CompanyID == company.Id);
                if (exists) continue;
                var salary = ExtractSalary(item.Description, item.Salary_Min, item.Salary_Max);

                var offer = new JobOffer
                {
                    Title = item.Title,
                    Level = DetermineLevel(item.Title),
                    Description = item.Full_Description ?? item.Description ?? "",
                    SalaryMin = salary.min,
                    SalaryMax = salary.max,
                    CompanyID = company.Id,
                    DatePosted = DateTime.Now
                };

                _context.JobOffers.Add(offer);

                var technologiesFound = ExtractTechnologies(offer.Description);

                foreach (var techName in technologiesFound)
                {
                    var techEntity = await _context.Technologies.FirstOrDefaultAsync(t => t.Name == techName);

                    if (techEntity == null)
                    {
                        techEntity = new Technology { Name = techName };
                        _context.Technologies.Add(techEntity);
                        await _context.SaveChangesAsync();
                    }
                    offer.Technologies.Add(techEntity);
                }

                await _context.SaveChangesAsync();
            }
        }
    }
}