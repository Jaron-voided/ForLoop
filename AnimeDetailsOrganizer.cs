namespace ForLoop;

internal class AnimeDetailsOrganizer
{
    internal List<AnimeDetails>[] SplitByRating(AnimeDetails[] allAnime)
    {
        List<AnimeDetails> GRatedAnime = new();
        List<AnimeDetails> PGRatedAnime = new();
        List<AnimeDetails> PG13RatedAnime = new();
        List<AnimeDetails> RRatedAnime = new();
        List<AnimeDetails> RPlusRatedAnime = new();
        List<AnimeDetails> RxRatedAnime = new();

        for (int i = 0; i < allAnime.Length; i++)
        {
            switch (allAnime[i].Rating)
            {
                case Enums.AnimeRating.G:
                    GRatedAnime.Add(allAnime[i]);
                    break;
                case Enums.AnimeRating.PG:
                    PGRatedAnime.Add(allAnime[i]);
                    break;
                case Enums.AnimeRating.PG13:
                    PG13RatedAnime.Add(allAnime[i]);
                    break;
                case Enums.AnimeRating.R:
                    RRatedAnime.Add(allAnime[i]);
                    break;
                case Enums.AnimeRating.RPlus:
                    RPlusRatedAnime.Add(allAnime[i]);
                    break;
                case Enums.AnimeRating.Rx:
                    RxRatedAnime.Add(allAnime[i]);
                    break;
                default:
                    break;
            }
        }

        List<AnimeDetails>[] organizedLists =
        [
            GRatedAnime,
            PGRatedAnime,
            PG13RatedAnime,
            RRatedAnime,
            RPlusRatedAnime,
            RxRatedAnime
        ];
        
        return organizedLists;
    }
}