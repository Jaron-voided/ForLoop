namespace ForLoop;

internal class AnimeTUI
{
    internal void Run(List<AnimeDetails>[] groupedLists)
    {
        var ratings = Enum.GetValues<Enums.AnimeRating>();

        Console.WriteLine("\nSelect a rating to view anime:");
        for (int i = 0; i < ratings.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {ratings[i]}");
        }

        Console.WriteLine("Enter number: ");

        int choice = int.Parse(Console.ReadLine());
        if (choice > 4)
        {
            Console.WriteLine("Really? Type Y or N");
            string decision = Console.ReadLine().ToUpper();
            if (decision == "Y")
            {
                Console.WriteLine("Ok, shame on you");
            }
            else
            {
                Console.WriteLine("Thought so");
                return;
            }
        }

        var selectedList = groupedLists[choice - 1];
        Console.WriteLine($"\n--- {ratings[choice - 1]} Rated Anime ---\n");

        if (selectedList.Count == 0)
        {
            Console.WriteLine("No anime found for this rating.");
            return;
        }
        

        foreach (var anime in selectedList)
        {
            Console.WriteLine(anime.Title);
        }
    }
}