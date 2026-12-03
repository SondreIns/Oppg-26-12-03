ArtifactService artifacts = new ArtifactService();
artifacts.Add(new Artifact("Echo Stone", "Moon", 73));
artifacts.Add(new Artifact("Broken Compass", "Earth", 12));
artifacts.Add(new Artifact("Glass Seed", "Mars", 48));
artifacts.Add(new Artifact("Signal Cube", "Moon", 91));
artifacts.Add(new Artifact("Cold Lens", "Europa", 28));

ConsolePlus.GetInput(artifacts);
ConsolePlus.WriteLine("Good bye", ConsoleColor.Magenta);