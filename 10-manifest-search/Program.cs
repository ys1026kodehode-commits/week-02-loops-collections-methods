using System.Reflection.Metadata;

List<string> manifest = new List<string> { "LENS", "BATTERY", "FILTER", "CABLE" };

Console.WriteLine(ContainsItem(manifest, "FILTER"));
Console.WriteLine(ContainsItem(manifest, "WRENCH"));

static bool ContainsItem(List<string> items, string search)
{
    // TODO: Søk med løkke.
    foreach(string search1 in items)
    {
        if(search1 == search)
        {
            return true;
        }
    }



    return false;
}
