using Microsoft.AspNetCore.Mvc;
using SIWTest.Shared;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SIWTest.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FustDataController : ControllerBase
{
    private static List<Dictionary<string, string>> _fustData = new();

    [HttpGet]
    public ActionResult<IEnumerable<Dictionary<string, string>>> Get()
    {
        return Ok(_fustData);
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        try
        {
            _fustData.Clear();
            using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
            var headerLine = await reader.ReadLineAsync();
            
            if (string.IsNullOrEmpty(headerLine))
                return BadRequest("Invalid CSV file");

            var headers = headerLine.Split(';');
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                var values = line.Split(';');
                var row = new Dictionary<string, string>();
                for (int i = 0; i < headers.Length && i < values.Length; i++)
                {
                    row[headers[i]] = values[i];
                }
                _fustData.Add(row);
            }

            return Ok(new { Message = $"Successfully loaded {_fustData.Count} rows of data." });
        }
        catch (Exception ex)
        {
            return BadRequest($"Error processing file: {ex.Message}");
        }
    }

    [HttpGet("summary")]
    public ActionResult<object> GetSummary()
    {
        if (_fustData.Count == 0)
            return Ok(new { Message = "No data available" });

        var brandData = _fustData
            .Where(r => r.ContainsKey("Marke") && !string.IsNullOrEmpty(r["Marke"]))
            .GroupBy(r => r["Marke"])
            .OrderByDescending(g => g.Count())
            .Take(10)
            .ToDictionary(g => g.Key, g => g.Count());

        var cityData = _fustData
            .Where(r => r.ContainsKey("City") && !string.IsNullOrEmpty(r["City"]))
            .GroupBy(r => r["City"])
            .OrderByDescending(g => g.Count())
            .Take(10)
            .ToDictionary(g => g.Key, g => g.Count());

        var statusData = _fustData
            .Where(r => r.ContainsKey("State") && !string.IsNullOrEmpty(r["State"]))
            .GroupBy(r => r["State"])
            .OrderByDescending(g => g.Count())
            .ToDictionary(g => g.Key, g => g.Count());

        return Ok(new
        {
            BrandDistribution = brandData,
            CityDistribution = cityData,
            StatusDistribution = statusData
        });
    }
}
