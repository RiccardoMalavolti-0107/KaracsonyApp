using System.Globalization;
using System.Text;
using KaracsonyApp;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo huCulture = new("hu-HU");

const string forrasFajl = "ajandekok.txt";
const string celFajl = "szanra_kesz_ajandekok.txt";

if (!File.Exists(forrasFajl))
{
    Console.WriteLine($"Hiba: A '{forrasFajl}' fájl nem található a kimeneti könyvtárban.");
    return;
}

List<Ajandek> ajandekok = File.ReadAllLines(forrasFajl, Encoding.UTF8)
    .Skip(1)
    .Where(sor => !string.IsNullOrWhiteSpace(sor))
    .Select(sor =>
    {
        string[] mezok = sor.Split('|');
        return new Ajandek(
            mezok[0].Trim(),
            mezok[1].Trim(),
            mezok[2].Trim(),
            mezok[3].Trim(),
            int.Parse(mezok[4].Trim()),
            int.Parse(mezok[5].Trim()),
            bool.Parse(mezok[6].Trim())
        );
    })
    .ToList();

Console.WriteLine($"Beolvasott ajándékok száma: {ajandekok.Count} db");

Console.WriteLine("1. Szűrés és egyedi értékek:");
int becsomagoltMax1000g = ajandekok.Count(a => a.Becsomagolva && a.SulyGramm <= 1000);
Console.WriteLine($"Becsomagolt, legfeljebb 1000 grammos ajándékok: {becsomagoltMax1000g} db");

List<string> kategoriak = ajandekok
    .Select(a => a.Kategoria)
    .Distinct()
    .ToList();
Console.WriteLine($"Előforduló kategóriák: {string.Join(", ", kategoriak)}");

Console.WriteLine("2. Top 3 legértékesebb karácsonyi ajándék:");
List<Ajandek> top3Ajandek = ajandekok
    .OrderByDescending(a => a.GyartasiKoltsegEur)
    .Take(3)
    .ToList();

foreach (Ajandek ajandek in top3Ajandek)
{
    Console.WriteLine(ajandek.ToString());
}

Console.WriteLine("3. Aggregációs statisztikák:");
int osszsuly = ajandekok.Sum(a => a.SulyGramm);
double atlagKoltseg = Math.Round(ajandekok.Average(a => a.GyartasiKoltsegEur), 1);
int maxSuly = ajandekok.Max(a => a.SulyGramm);
int minSuly = ajandekok.Min(a => a.SulyGramm);

Console.WriteLine($"Ajándékok összsúlya: {osszsuly} g");
Console.WriteLine($"Átlagos gyártási költség: {atlagKoltseg.ToString("0.0", huCulture)} EUR");
Console.WriteLine($"Legnagyobb súly: {maxSuly} g");
Console.WriteLine($"Legkisebb súly: {minSuly} g");

Console.WriteLine("4. Elemkeresés és szélsőértékek:");
Ajandek? legdragabb = ajandekok
    .OrderByDescending(a => a.GyartasiKoltsegEur)
    .FirstOrDefault();
if (legdragabb is not null)
{
    Console.WriteLine($"Legdrágább ajándék: {legdragabb.Kod} - {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEur} EUR)");
}

Ajandek? legkonnyebb = ajandekok
    .OrderBy(a => a.SulyGramm)
    .FirstOrDefault();
if (legkonnyebb is not null)
{
    Console.WriteLine($"Legkönnyebb ajándék: {legkonnyebb.Kod} - {legkonnyebb.AjandekNev} ({legkonnyebb.SulyGramm} g)");
}

Ajandek? aj105 = ajandekok.FirstOrDefault(a => a.Kod == "AJ-105");
if (aj105 is not null)
{
    Console.WriteLine($"AJ-105 kódú ajándék: {aj105.AjandekNev} ({aj105.Kategoria} - {aj105.Muhely})");
}

Ajandek? elsoBecsomagolatlanElektronika = ajandekok
    .FirstOrDefault(a => a.Kategoria == "Elektronika" && !a.Becsomagolva);
if (elsoBecsomagolatlanElektronika is not null)
{
    Console.WriteLine($"Első becsomagolatlan elektronikai ajándék: {elsoBecsomagolatlanElektronika.Kod} - {elsoBecsomagolatlanElektronika.AjandekNev}");
}

Console.WriteLine("5. Logikai vizsgálatok:");
bool van2000gFeletti = ajandekok.Any(a => a.SulyGramm > 2000);
Console.WriteLine($"Van 2000 gramm feletti ajándék: {(van2000gFeletti ? "Igen" : "Nem")}");

bool mindenMin10Eur = ajandekok.All(a => a.GyartasiKoltsegEur >= 10);
Console.WriteLine($"Minden ajándék költsége legalább 10 EUR: {(mindenMin10Eur ? "Igen" : "Nem")}");

List<string> muhelyek = ajandekok
    .Select(a => a.Muhely)
    .Distinct()
    .ToList();
bool szerepelJegpalota = muhelyek.Contains("Jegpalota-muhely");
Console.WriteLine($"Szerepel a Jegpalota-muhely: {(szerepelJegpalota ? "Szerepel" : "Nem szerepel")}");

Console.WriteLine("6. Műhelyenkénti összesítés:");
var muhelyOsszesites = ajandekok
    .GroupBy(a => a.Muhely)
    .Select(g => new
    {
        Muhely = g.Key,
        Darab = g.Count(),
        OsszKoltseg = g.Sum(a => a.GyartasiKoltsegEur)
    });

foreach (var csoport in muhelyOsszesites)
{
    Console.WriteLine($"- {csoport.Muhely}: {csoport.Darab} db ajándék | Összköltség: {csoport.OsszKoltseg} EUR");
}

IEnumerable<string> szanraKeszSorok = ajandekok
    .Where(a => a.Becsomagolva)
    .OrderBy(a => a.AjandekNev, StringComparer.Ordinal)
    .Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEur}");

File.WriteAllLines(celFajl, szanraKeszSorok, Encoding.UTF8);
Console.WriteLine($"A {celFajl} fájl sikeresen elkészült.");    