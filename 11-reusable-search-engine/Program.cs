ArtifactArchive archive = new ArtifactArchive();
archive.Add(new Artifact("Echo Stone", "Moon", 73));
archive.Add(new Artifact("Broken Compass", "Earth", 12));
archive.Add(new Artifact("Glass Seed", "Mars", 48));
archive.Add(new Artifact("Signal Cube", "Moon", 91));

List<Artifact> highRisk = archive.FindArtifacts(n => n.Risk >= 90);
List<Artifact> fromMoon = archive.FindArtifacts(n => n.Origin.Equals("Moon"));
List<Artifact> containsLetterN = archive.FindArtifacts(n => n.Name.ToUpper().Contains('N'));

foreach(Artifact artifact in highRisk) ConsolePlus($"{artifact.Name} has a risk of {artifact.Risk}", ConsoleColor.Red);
Console.WriteLine("-------------------------");
foreach(Artifact artifact in fromMoon) ConsolePlus($"{artifact.Name} is from the moon", ConsoleColor.Gray);
Console.WriteLine("-------------------------");
foreach(Artifact artifact in containsLetterN) ConsolePlus($"{artifact.Name} contains the letter N", ConsoleColor.Cyan);

// -------------------------------------------------------
void ConsolePlus(string msg, ConsoleColor col)
{
    ConsoleColor original = Console.ForegroundColor;
    Console.ForegroundColor = col;
    Console.WriteLine(msg, col);
    Console.ForegroundColor = original;
}

