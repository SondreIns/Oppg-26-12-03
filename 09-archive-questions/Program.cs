List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


bool highRisk = artifacts.Any(n => n.Risk > 90);

// skreiv originalt artifacts.Where(n => n.Origin.Equals("Mars)).Count(); men vscode foreslo eit kortare alternativ
int numFromMars = artifacts.Count(n => n.Origin.ToUpper().Equals("MARS"));

// Forskjellen på list.Count og linq Count er at list.Count hentar antall direkte frå list klassen sin Count property, 
// mens linq count teller gjennom lista
int numTotal = artifacts.Count;

bool fromVenus = artifacts.Any(n => n.Origin.ToUpper().Equals("VENUS"));

ConsolePlus($"Any high risk? {highRisk}", ConsoleColor.Cyan);
ConsolePlus($"Number of artifacts from mars: {numFromMars}", ConsoleColor.Red);
ConsolePlus($"Total number of artifacts: {numTotal}", ConsoleColor.Green);
ConsolePlus($"Any artifacts from venus? {fromVenus}", ConsoleColor.Yellow);

// -------------------------------------------------------
void ConsolePlus(string msg, ConsoleColor col)
{
    ConsoleColor original = Console.ForegroundColor;
    Console.ForegroundColor = col;
    Console.WriteLine(msg, col);
    Console.ForegroundColor = original;
}

