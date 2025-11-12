using System.Globalization;
using CsvHelper;

namespace ForLoop;

internal class AnimeDetailsParser
{
    private readonly string _detailsPath;

    internal AnimeDetailsParser(string detailsPath = "./details.csv")
    {
        _detailsPath = detailsPath;
    }
    
    internal AnimeDetailsDto[] Parse()
    {
        using var reader = new StreamReader(_detailsPath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        AnimeDetailsDto[] details = csv.GetRecords<AnimeDetailsDto>().ToArray();

        return details;
    }
}
