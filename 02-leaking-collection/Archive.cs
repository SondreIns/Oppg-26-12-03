public class Archive
{
    private List<string> entries = new List<string>();

    public int Count => entries.Count;

    public void Add(string entry)
    {
        entries.Add(entry);
    }

    public List<string> GetEntries()
    {
        // vscode foreslo List<string> result = [.. entries]; - detta er ein syntaks eg ikkje er vane med
        List<string> result = new();
        foreach(string entry in entries)
        {
            result.Add(entry);
        }
        return result;
    }
}
