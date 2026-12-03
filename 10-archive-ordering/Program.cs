List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

Console.WriteLine("By name");
List<string> orderedByName = artifacts.Where(n => n.Risk >= 30).OrderBy(n => n.Name).Select(n => $"{n.Name}: {n.Risk}").ToList();
foreach(string artifact in orderedByName) ConsolePlus(artifact, ConsoleColor.Green);

Console.WriteLine();

Console.WriteLine("By risk");
// Tolka punkt 2 (order by risk) som ei liste som inkluderer alle artifacts, ikkje berre >= 30
// Dersom det er kun >= 30 ville det vore likt, men begynt med artifacts.Where(n => n.Risk >= 30).OrderBy......
List<string> orderedByRisk = artifacts.OrderBy(n => n.Risk).Select(n => $"{n.Name}: {n.Risk}").ToList();
foreach(string artifact in orderedByRisk) ConsolePlus(artifact, ConsoleColor.Red);

// -------------------------------------------------------
void ConsolePlus(string msg, ConsoleColor col)
{
    ConsoleColor original = Console.ForegroundColor;
    Console.ForegroundColor = col;
    Console.WriteLine(msg, col);
    Console.ForegroundColor = original;
}
