using System.ComponentModel;

List<string> specimens = new List<string>();
while (true)
{
    Console.Write("Command (ADD/REMOVE/LIST/COUNT/QUIT): ");
    string? command = Console.ReadLine();
    // TODO: Implementer kommandoene.
    // Tips: specimens må IKKE opprettes på nytt inne i løkken.


    if(command == "ADD")
    {
        Console.Write("Skriv navn: ");
        string? nvn = Console.ReadLine();
        specimens.Add(nvn);

    }

    else if(command == "LIST")
    {
        foreach(string i in specimens)
        {
            Console.WriteLine($"Specimen: {i}");
        }
    }

    else if(command == "REMOVE")
    {
        Console.Write($"Du må velge navnet du vil fjerne: ");
        
        foreach(string i in specimens)
        {
            Console.WriteLine($"Specimen: {i}");
        }
        Console.Write("");
        string? nvnRM = Console.ReadLine();
        specimens.Remove($"{nvnRM}");

    }

    else if(command == "COUNT")
    {
        Console.WriteLine($"Counts: {specimens.Count}");
    }

    else if (command == "QUIT" )
    {
        break;
    }
    
    else
    {
        Console.WriteLine("Wrong command");
    }
}



//ADD → les et navn og legg det til
//REMOVE → les et navn og fjern det
//LIST → skriv alle navn
//COUNT → skriv antall
//QUIT → avslutt