List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

List<string> namn = artifacts.Select(n => n.Name).ToList();
List<int> risk = artifacts.Select(n => n.Risk).ToList();
List<string> formatert = artifacts.Select(n=>
{
    return $"{n.Name} ({n.Origin})";
}).ToList();

foreach(string name in namn) ConsolePlus(name, ConsoleColor.Yellow);
Console.WriteLine("----------------------------");
foreach(int risiko in risk) ConsolePlus(risiko.ToString(), ConsoleColor.Red);
Console.WriteLine("----------------------------");
foreach(string formatertString in formatert) ConsolePlus(formatertString, ConsoleColor.Green);

// Lagar ein liten metode som gjer det lettare å sjå forskjell på output
void ConsolePlus(string msg, ConsoleColor col)
{
    ConsoleColor original = Console.ForegroundColor;
    Console.ForegroundColor = col;
    Console.WriteLine(msg, col);
    Console.ForegroundColor = original;
}