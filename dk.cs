public class Dk : Character
{
    public List<string> Alias { get; set; } = [];
    public string? Species { get; set; } //might need more implementation

    public override string Display()
    {
        return $"Id: {Id}\nSpecies: {Species}\nName: {Name}\nDescription: {Description}\nAlias: {string.Join(", ", Alias)}\n";
    }
}
