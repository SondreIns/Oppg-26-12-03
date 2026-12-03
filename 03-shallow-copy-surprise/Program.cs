DroneVault vault = new DroneVault();
vault.Add(new Drone("Delta"));
vault.Add(new Drone("Echo"));

List<Drone> copy = vault.GetDrones();

Console.WriteLine(copy[0].Name);
copy.RemoveAt(0);
Console.WriteLine(copy[0].Name);
copy[0].Name = "Reginald";
Console.WriteLine(vault.GetDrones()[0].Name);
Console.WriteLine(copy[0].Name);
Console.WriteLine($"Vault count: {vault.Count}");
vault.PrintAll();