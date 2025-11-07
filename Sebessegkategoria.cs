class Sebessegkategoria
{
    private int utazosebesseg;
    public string Kategorianev => utazosebesseg switch
    {
        < 500 => "Alacsony sebességű",
        < 1000 => "Szubszonikus",
        < 1200 => "Transzszonikus",
        _ => "Szuperszonikus"
    };
    public Sebessegkategoria(int utazosebesseg)
    {
        this.utazosebesseg = utazosebesseg;
    }
}