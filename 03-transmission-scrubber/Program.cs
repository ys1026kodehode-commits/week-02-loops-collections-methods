string transmission = "AX?19??Q";
int markerCount = 0;

for(int i = 0; i < transmission.Length -1; i++)
{
    if(transmission[i] == '?')
    {
        markerCount++;
    
        Console.WriteLine($"we found ? at index {i}");
    }


}








Console.WriteLine($"Marker count: {markerCount}");



//hvor mange ? som finnes
//indeksene der ? forekommer