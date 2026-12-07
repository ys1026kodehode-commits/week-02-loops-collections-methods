string[] planetCodes = { "ORION-4", "KAPPA-9", "LYRA-2", "NOVA-7", "VEGA-3" };
bool found = false;

// TODO: Skriv Length, første og siste element.
// TODO: Finn KAPPA-9 med en løkke.

for(int i = 0; i < planetCodes.Length; i++)
{

    if(planetCodes[i] == "KAPPA-9")
    {
        found = true;
    }

}

Console.WriteLine($"All codes: {planetCodes.Length}");
Console.WriteLine($"Fist code: {planetCodes[0]}");
Console.WriteLine($"Last code:{planetCodes.Length - 1}");

Console.WriteLine($"Found KAPPA-9: {found}");

//Skriv antall elementer med .Length.
//Skriv første og siste kode ved indeks.
//Bruk en løkke til å finne om "KAPPA-9" finnes.
//Lagre resultatet i found.