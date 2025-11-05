namespace LinqProgram
{
  public class Digimon //it is a class, a blueprint for creating objects or a template that describes what a single Digimon is supposed to have. it does not store any data yet - it just says "Every Digimonwill have a Number, a Name, a Stage, etc.
  {
    public int Number { get; set; }
    public string Name { get; set; }
    public string Stage { get; set; }
    public string Type { get; set; }
    public string Attribute { get; set; }
    public int Memory { get; set; }
    public int EquipSlots { get; set; }
    public int HP { get; set; }
    public int SP { get; set; }
    public int Atk { get; set; }
    public int Def { get; set; }
    public int Int { get; set; }
    public int Spd { get; set; }
  }
}