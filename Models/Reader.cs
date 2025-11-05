using System.ComponentModel.Design;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Threading.Tasks.Dataflow;
using LinqProgram;

namespace LinqProgram
{
  public class Reader
  {
    public List<Digimon> ReadList()
    {
      //this is where we are going to store digimon objects, in plain english it would mean "i want a list that can hold Digimon ojects and call it allDigimons
      List<Digimon> allDigimons = new List<Digimon>();

      //This means read through digimonlist.csv and store it in a fixed-size list (an array called "lines") where each item is a string
      string[] lines = File.ReadAllLines("digimonlist.csv");

      // a for loop, i=1(it starts from 1, because 0 is a header line), loops through until this "i<lines.length" is correct. "i++" keeps incrementing so it does not wrun forever.
      for (int i = 1; i < lines.Length; i++)
      {
        //splits lines content by comma and stores it inside list parts
        string[] parts = lines[i].Split(',');

        //creating a new Digimon object and filling in its Number, Name, Stage, etc. from a line of data that was split into parts
        Digimon digimon = new Digimon
        {
          Number = Convert.ToInt32(parts[0]),// these are properties of class Digimon
          Name = parts[1],
          Stage = parts[2],
          Type = parts[3],
          Attribute = parts[4],
          Memory = Convert.ToInt32(parts[5]),
          EquipSlots = Convert.ToInt32(parts[6]),
          HP = Convert.ToInt32(parts[7]),
          SP = Convert.ToInt32(parts[8]),
          Atk = Convert.ToInt32(parts[9]),
          Def = Convert.ToInt32(parts[10]),
          Int = Convert.ToInt32(parts[11]),
          Spd = Convert.ToInt32(parts[12])
        };
        allDigimons.Add(digimon);
      }
      return allDigimons;
    }
  }
}