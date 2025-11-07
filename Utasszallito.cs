using System.ComponentModel.DataAnnotations;

class Utasszallito
{
    public string Tipus { get; set; }
    public int Ev { get; set; }
    private string UtasStr { get; set; }
    public (int Min, int Max) Utas 
    { 
        get
        {
            if (UtasStr.Contains('-'))
            {
                var v = UtasStr.Split('-');
                return (
                    Min: int.Parse(v[0]),
                    Max: int.Parse(v[1]));
            }
            else
            {
                return (
                    Min: int.Parse(UtasStr), 
                    Max: int.Parse(UtasStr));
            }
        }
    }
    public string SzemelyretStr { get; set; }
    public (int? Min, int Max) Szemelyzet { get; }
    public int Utazosebesseg { get; set; }
    public int Felszallotomeg { get; set; }
    public float Fesztav { get; set; }

    public override string ToString() =>
        $"\tTípus: {Tipus}\n" +
        $"\tElső felszállás: {Ev}\n" +
        $"\tUtasok száma: {UtasStr}\n" +
        $"\tSzemélyzet: {SzemelyretStr}\n" +
        $"\tUtazósebesség: {Utazosebesseg} km/h";

    public Utasszallito(string sor)
    {
        var v = sor.Split(';');
        Tipus = v[0];
        Ev = int.Parse(v[1]);
        UtasStr = v[2];
        SzemelyretStr = v[3];
        Utazosebesseg = int.Parse(v[4]);
        Felszallotomeg = int.Parse(v[5]);
        Fesztav = float.Parse(v[6]);
        //TODO: , vagy . prob ???   
    }

}
