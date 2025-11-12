namespace ForLoop;

internal class AnimeDetailsTransformer
{
    internal AnimeDetails[] NormalizeRatings(AnimeDetailsDto[] rawDetails)
    {
        AnimeDetailsDto[] filteredData = Filter(rawDetails);
        
        var mapper = new AnimeDetailsMapper();
        AnimeDetails[] NormalizedDetails = new AnimeDetails[filteredData.Length];
        
        for (var i = 0; i < filteredData.Length; i++)
        {
            NormalizedDetails[i]  = mapper.Map(filteredData[i]);
        }
        
        return NormalizedDetails;
    }

    private AnimeDetailsDto[] Filter(AnimeDetailsDto[] rawDetails, double minScore = 8.0)
    {
        return rawDetails
            .Where(a => a.Score.HasValue &&  a.Score.Value >= minScore)
            .ToArray();
    }
}