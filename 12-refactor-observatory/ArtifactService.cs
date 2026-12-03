public class ArtifactService
{
    private List<Artifact> _artifacts = new();

    public void Add(Artifact artifact) => _artifacts.Add(artifact);

    // Fekk nyleg veta at å bruka ToList på list lagar ei ny liste, treng ikkje kopiere elementer med foreach loop
    public List<Artifact> GetArtifacts() => _artifacts.ToList();

    public List<Artifact> GetArtifacts(Func<Artifact, bool> predicate)
    {
        return _artifacts.Where(n => predicate(n)).ToList();
    }
}