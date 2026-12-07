Console.WriteLine("Use command HELP for see options");
while (true)
{
    Console.Write("Command: ");
    string? command = Console.ReadLine();

    // TODO: Avslutt med break når command er EXIT eller null.
    // TODO: Ellers skriv Received: <command>.

    if (command == "EXIT" || command == null)
    {
        break;
    }
    
    else if(command == "HELP")
    {
        Console.WriteLine("Commands: \nHELP - witch options do u have.\nHI - just try it.\nEXIT - use for close this session.");
    }

    else if(command == "HI")
    {
        Console.WriteLine("Hi my friend.");
    }
    

    Console.WriteLine($"Received: {command}");

}

Console.WriteLine("Receiver stopped.");



//Bruk while (true) eller tilsvarende kontinuerlig løkke.
//Les input med Console.ReadLine().
//Når input er EXIT, bruk break.
//All annen input skal skrives tilbake som Received: ....
//null kan behandles som EXIT.