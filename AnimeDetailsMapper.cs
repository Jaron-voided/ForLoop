namespace ForLoop;

internal class AnimeDetailsMapper
{
    internal AnimeDetails Map(AnimeDetailsDto rawDetails)
    {
        var modelAnime = new AnimeDetails
        {
            MalId = rawDetails.MalId,
            Title = rawDetails.Title,
            ImageUrl = rawDetails.ImageUrl,
            Type = 0,
            Status = 0,
            Score = rawDetails.Score,
            StartDate = rawDetails.StartDate,
            EndDate = rawDetails.EndDate,
            Synopsis = rawDetails.Synopsis,
            Rank = rawDetails.Rank,
            Popularity = rawDetails.Popularity,
            Genres = rawDetails.Genres,
            Rating = 0,
            Episodes = rawDetails.Episodes,
            Season = rawDetails.Season,
            Year = rawDetails.Year,
            Streaming = rawDetails.Streaming
        };

        MapType(rawDetails, modelAnime);
        MapStatus(rawDetails, modelAnime);
        MapRating(rawDetails, modelAnime);

        return modelAnime;
    }

    private static void MapType(AnimeDetailsDto dto, AnimeDetails model)
    {
        switch (dto.RawType)
        {
            case "TV":
                model.Type = Enums.AnimeType.TV;
                break;
            case "Movie":
                model.Type = Enums.AnimeType.Movie;
                break;
            case "OVA":
                model.Type = Enums.AnimeType.OVA;
                break;
            case "ONA":
                model.Type = Enums.AnimeType.ONA;
                break;
            case "Special":
                model.Type = Enums.AnimeType.Special;
                break;
            case "TV Special":
                model.Type = Enums.AnimeType.TVSpecial;
                break;
            case "Music":
                model.Type = Enums.AnimeType.Music;
                break;
            case "PV":
                model.Type = Enums.AnimeType.PV;
                break;
            case "CM":
                model.Type = Enums.AnimeType.CM;
                break;
        }
    }
    
    private static void MapStatus(AnimeDetailsDto dto, AnimeDetails model)
    {
        switch (dto.RawStatus)
        {
            case "Finished Airing":
                model.Status = Enums.AnimeStatus.FinishedAiring;
                break;
            case "Currently Airing":
                model.Status = Enums.AnimeStatus.CurrentlyAiring;
                break;
            case "Not yet aired":
                model.Status = Enums.AnimeStatus.NotYetAired;
                break;
        }
    }

    private static void MapRating(AnimeDetailsDto dto, AnimeDetails model)
    {
        var rating = dto.RawRating?.Trim() ?? string.Empty;

        if (rating.StartsWith("PG-13"))
            model.Rating = Enums.AnimeRating.PG13;
        else if (rating.StartsWith("R+"))
            model.Rating = Enums.AnimeRating.RPlus;
        else if (rating.StartsWith("Rx"))
            model.Rating = Enums.AnimeRating.Rx;
        else if (rating.StartsWith("R"))
            model.Rating = Enums.AnimeRating.R;
        else if (rating.StartsWith("PG"))
            model.Rating = Enums.AnimeRating.PG;
        else if (rating.StartsWith("G"))
            model.Rating = Enums.AnimeRating.G;
    }
}