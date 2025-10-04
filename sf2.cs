public class Sf2 : Character
{
  public List<string> Alias { get; set; } = [];
  public string? Moves { get; set; } //might need further implementation

  public override string Display()
    {
        return $"Id: {Id}\nName: {Name}\nDescription: {Description}\nMoves: {Moves}Alias: {string.Join(", ", Alias)}\n";
    }
}