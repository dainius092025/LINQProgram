using System.Security.Cryptography.X509Certificates;
using LinqProgram;

namespace LinqProgram
{
  public class Program
  {
    public static void Main(string[] args)
    {
      //creating an instance of Reader to read CSV file
      Reader reader = new Reader();
      //call the Readlist method to get all digimons
      List<Digimon> digimons = reader.ReadList();

      var allNames = digimons.Select(d => d.Name);
      /*
            Console.WriteLine("All Digimon names: ");
            foreach (var name in allNames)
              Console.WriteLine(name);
      
      //create a new variable where we save filtered list
      var allMaxHPSorted = digimons.OrderByDescending(d => d.HP)
                                   .Where(n => n.HP % 2 == 0);

      foreach (var d in allMaxHPSorted)
        Console.WriteLine($"{d.Name}: HP {d.HP}");
        */

      //From each digimon, it picks only three properties(Name, Atk, Attribute) and puts them into a new, temporary object.
      //before .ToList() sortedList is not a real list yet — it’s an IEnumerable (a “lazy” query), The OrderBy and Select are not actually executed until you loop through sortedList like in line 40-41, and each time you loop through it th eLINQ runs again.
      var sortedList = digimons.OrderBy(d => d.Attribute)//Sorts the list of digimons alphabetically by their Attribute
                               .Select(d => new { d.Name, d.Atk, d.Attribute });//From each digimons, it picks only three properties (Name, Atk, Attribute) and puts them into a new, temporary object.

      var groupBy = digimons.GroupBy(d => d.Attribute)
                            .ToList();//with ToList() the query is executed immediately, the data is actually stored in memory as a List<T> and yuo can loop through it as many times as you like without rerunning the LINQ.so basicaly it  forces the LINQ query to run immediately and gives you a real list you can reuse and the newly created generic list lets you use methods like .Count, .ADd, .Remove and others that i do not remember.
      Console.WriteLine($"WE have {groupBy.Count} in digimonList.csv file.");
      foreach (var group in groupBy)
        Console.WriteLine($"we have {group.Key} groups in Digimon universe");
      /*
            foreach (var digimon in sortedList)
              Console.WriteLine($"{digimon.Name} --> {digimon.Atk} -->{digimon.Attribute}");
      */
    }
  }
}