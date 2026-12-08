List<string> repairs = new List<string>
{
    "Replace antenna",
    "CANCELLED: Paint corridor",
    "Seal cargo hatch",
    "Recalibrate sensor",
    "CANCELLED: Move storage crate"
};

int jobNumber = 1;

foreach (string repair in repairs)
{
    // TODO: Hopp over kansellerte jobber og nummerer resten.

    if(repair.StartsWith("CANCELLED:"))
    {
        continue;
    }
    else
    {
        Console.WriteLine($"Job {jobNumber} - {repair}");
    }

    jobNumber++;

    

    
}







//hoppe over kansellerte jobber
//nummerere bare jobbene som faktisk skal utføres fra 1 og oppover
//skrive f.eks. Job 1: Replace antenna