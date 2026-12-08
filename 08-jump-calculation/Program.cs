using System.IO.Pipelines;

Console.WriteLine(CalculateFuel(10, 3, 5));
Console.WriteLine(CalculateFuel(0, 4, 12));
Console.WriteLine(CalculateFuel(7, 2, 0));

static int CalculateFuel(int distance, int fuelPerUnit, int reserve)
{
    // TODO

    int resultat = distance * fuelPerUnit + reserve;
    return resultat;
}
