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
            else return (
                    Min: int.Parse(UtasStr), 
                    Max: int.Parse(UtasStr));
        }
    }
    public string SzemelyzetStr { get; set; }
    public (int Min, int Max) Szemelyzet
    { 
        get
        {
            if (SzemelyzetStr.Contains('-'))
            {
                var v = SzemelyzetStr.Split('-');
                return (
                    Min: int.Parse(v[0]),
                    Max: int.Parse(v[1]));
            }
            else return (
                    Min: int.Parse(SzemelyzetStr),
                    Max: int.Parse(SzemelyzetStr));
        }
    }
    public int Utazosebesseg { get; set; }
    public int Felszallotomeg { get; set; }
    public float Fesztav { get; set; }

    public string SebessegKategoria => 
        new Sebessegkategoria(Utazosebesseg).Kategorianev;

    public override string ToString() =>
        $"\tTípus: {Tipus}\n" +
        $"\tElső felszállás: {Ev}\n" +
        $"\tUtasok száma: {UtasStr} fő\n" +
        $"\tSzemélyzet: {SzemelyzetStr} fő\n" +
        $"\tUtazósebesség: {Utazosebesseg} km/h";

    public Utasszallito(string sor)
    {
        var v = sor.Split(';');
        Tipus = v[0];
        Ev = int.Parse(v[1]);
        UtasStr = v[2];
        SzemelyzetStr = v[3];
        Utazosebesseg = int.Parse(v[4]);
        Felszallotomeg = int.Parse(v[5]);
        Fesztav = float.Parse(v[6]);
    }

}
