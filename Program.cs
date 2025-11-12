List<Utasszallito> utasszallitok = [];

List<string> osszesKategoria = [
    "Alacsony sebességű",
    "Szubszonikus",
    "Transzszonikus",
    "Szuperszonikus"];

using StreamReader sr = new("..\\..\\..\\resources\\utasszallitok.txt");
_ = sr.ReadLine();
while (!sr.EndOfStream) utasszallitok.Add(new(sr.ReadLine()));

Console.WriteLine($"4f: adatsorok szama: {utasszallitok.Count}");

var f5 = utasszallitok.Count(u => u.Tipus.StartsWith("Boeing"));
Console.WriteLine($"5f: Boeing típuszú repülőgépek száma: {f5} db");

var f6 = utasszallitok.MaxBy(u => u.Utas.Max);
Console.WriteLine($"6f: a legtöbb utas szállítására alkalmas típusz: \n{f6}");

//var f7MeglevoKategoriak = utasszallitok
//    .Select(u => u.SebessegKategoria).Distinct();
//var f7HianyzoKategoriak = osszesKategoria.Except(f7MeglevoKategoriak);

var f7 = osszesKategoria.Except(
    utasszallitok.Select(u => u.SebessegKategoria)
    .Distinct());

Console.WriteLine($"7f: {(f7.Any() 
    ? $"a következő sebességkategóriákban NEM gyártottak utasszállítót:" +
      $"\n\t{string.Join(' ', f7)}"
    : "MINDEN sebességkategóriában gyártottak utasszállítót!")}");