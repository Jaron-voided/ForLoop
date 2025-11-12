namespace ForLoop;

internal class AnimeOrchestrator
{
    private readonly AnimeDetailsParser _parser;
    private readonly AnimeDetailsTransformer _transformer;
    private readonly AnimeDetailsOrganizer _organizer;
    private readonly AnimeTUI _tui;

    internal AnimeOrchestrator()
    {
        _parser = new AnimeDetailsParser();
        _transformer = new AnimeDetailsTransformer();
        _organizer = new AnimeDetailsOrganizer();
        _tui = new AnimeTUI();
    }

    internal void Run()
    {
        Console.WriteLine("Loading anime data...");

        // 1️⃣ Parse
        var rawDetails = _parser.Parse();
        Console.WriteLine($"Parsed {rawDetails.Length} anime entries.");

        // 2️⃣ Transform
        var normalized = _transformer.NormalizeRatings(rawDetails);
        Console.WriteLine("Transformation complete.");

        // 3️⃣ Organize
        var grouped = _organizer.SplitByRating(normalized);

        // 4️⃣ CLI interaction
        _tui.Run(grouped);
    }
}