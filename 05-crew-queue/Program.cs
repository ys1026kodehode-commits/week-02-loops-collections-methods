using System.ComponentModel;
using System.Runtime.CompilerServices;

List<string> crew = new List<string> { "Bex", "Ivo", "Nia" };
crew.Add("Mira");
crew.Add("Sol");
crew.Remove("Bex");
// TODO: Endre listen etter instruksjonene.


Console.WriteLine($"Crew count: {crew.Count}");

// TODO: Skriv alle navn med en løkke.

foreach(string i in crew)
{
    Console.WriteLine($"Antall: {i}");
}



//Legg til "Mira" og "Sol".
//Fjern "Bex".
///Skriv antall personer med .Count.
//Iterer over den ferdige listen og skriv alle navn.