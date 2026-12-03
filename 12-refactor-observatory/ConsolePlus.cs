// Betre som ein eigen klasse
public static class ConsolePlus
{
    public static void Write(string msg, ConsoleColor col)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = col;
        Console.Write(msg);
        Console.ForegroundColor = original;
    }

    public static void WriteLine(string msg, ConsoleColor col)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = col;
        Console.WriteLine(msg);
        Console.ForegroundColor = original;
    }

    public static void GetInput(ArtifactService service)
    {
        bool run = true;
        while (run)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Show all");
            Console.WriteLine("2 - Show high risk");
            Console.WriteLine("3 - Search origin");
            Console.WriteLine("4 - Quit");
            Write("Choice: ", ConsoleColor.Green);

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    foreach (Artifact artifact in service.GetArtifacts())
                    {
                        WriteLine(artifact.ToString(), ConsoleColor.Yellow);
                    }
                    break;

                case "2":
                    List<Artifact> highRisk = service.GetArtifacts(n => n.Risk >= 60);
                    foreach (Artifact artifact in highRisk)
                    {
                        WriteLine($"{artifact.Name} | {artifact.Risk}", ConsoleColor.Red);
                    }
                    break;

                case "3":
                    Write("Origin: ", ConsoleColor.Green);
                    string? origin = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(origin))
                    {
                        List<Artifact> matches = service.GetArtifacts(n => n.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase));

                        foreach (Artifact artifact in matches)
                        {
                            WriteLine(artifact.Name, ConsoleColor.Cyan);
                        }
                    }
                    break;
                case "4":
                    return;
                default:
                    WriteLine("Unknown choice", ConsoleColor.Red);
                    break;
            }
        }
    }
}