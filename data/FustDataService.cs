using System.Text;

namespace SIWTest.Data;

public class FustDataService
{
    private List<Dictionary<string, string>> _fustData = new();
    public event Action? OnDataChanged;

    public IReadOnlyList<Dictionary<string, string>> FustData => _fustData;

    public async Task LoadFromFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            await LoadFromStream(File.OpenRead(filePath));
        }
    }

    public async Task LoadFromStream(Stream stream)
    {
        _fustData.Clear();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        var headerLine = await reader.ReadLineAsync();
        if (!string.IsNullOrEmpty(headerLine))
        {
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
        }
        OnDataChanged?.Invoke();
    }
}
