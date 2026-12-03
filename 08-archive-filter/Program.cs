List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

Artifact[] highRisk = artifacts.Where(n => n.Risk >= 60).ToArray();
Artifact[] fromMoon = artifacts.Where(n => n.Origin == "Moon").ToArray();
Artifact[] containsE = artifacts.Where(n => n.Name.ToUpper().Contains('E')).ToArray();

// Override tostring i artifact klassen
Console.WriteLine("HIGH RISK:");
foreach(Artifact artifact in highRisk) ConsolePlus(artifact.ToString(), ConsoleColor.Red);
Console.WriteLine("---------------------------------");
Console.WriteLine("FROM MOON:");
foreach (Artifact artifact in fromMoon) ConsolePlus(artifact.ToString(), ConsoleColor.Yellow);
Console.WriteLine("---------------------------------");
Console.WriteLine("NAME CONTAINS E");
foreach (Artifact artifact in containsE) ConsolePlus(artifact.ToString(), ConsoleColor.Cyan);

// -------------------------------------------------------
void ConsolePlus(string msg, ConsoleColor col)
{
    ConsoleColor original = Console.ForegroundColor;
    Console.ForegroundColor = col;
    Console.WriteLine(msg, col);
    Console.ForegroundColor = original;
}