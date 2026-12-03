public class DroneVault
{
    private List<Drone> drones = new List<Drone>();
    public int Count => drones.Count;

    public void Add(Drone drone)
    {
        drones.Add(drone);
    }

    public List<Drone> GetDrones()
    {
        // Prøvar med foreslått syntax
        return [.. drones];
    }

    public void PrintAll()
    {
        foreach (Drone drone in drones)
        {
            Console.WriteLine(drone.Name);
        }
    }
}
