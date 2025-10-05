public class Sf2 : Character
{
  public List<string> Alias { get; set; } = [];
  public List<string> Moves { get; set; } = []; //changed to List<string>

  public override string Display()
    {
        return $"Id: {Id}\nName: {Name}\nDescription: {Description}\nMoves: {string.Join(", ", Moves)}\nAlias: {string.Join(", ", Alias)}\n";
    }
}