using System.Globalization;
using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(student => string.Equals(student.Miasto, "Warsaw", StringComparison.OrdinalIgnoreCase))
            .Select(student => $"{student.NumerIndeksu} | {student.Imie} {student.Nazwisko} | {student.Miasto}");
    }

    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci.Select(student => student.Email);
    }

    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(student => student.Nazwisko)
            .ThenBy(student => student.Imie)
            .Select(student => $"{student.NumerIndeksu} | {student.Imie} {student.Nazwisko}");
    }

    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(p => string.Equals(p.Kategoria, "Analytics", StringComparison.OrdinalIgnoreCase));

        return przedmiot is null
            ? ["Brak przedmiotu z kategorii Analytics."]
            : [$"{przedmiot.Nazwa} | {przedmiot.DataStartu:yyyy-MM-dd}"];
    }

    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        return [DaneUczelni.Zapisy.Any(z => !z.CzyAktywny) ? "Tak" : "Nie"];
    }

    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        return [DaneUczelni.Prowadzacy.All(p => !string.IsNullOrWhiteSpace(p.Katedra)) ? "Tak" : "Nie"];
    }

    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        return [DaneUczelni.Zapisy.Count(z => z.CzyAktywny).ToString(CultureInfo.InvariantCulture)];
    }

    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(student => student.Miasto)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(miasto => miasto)
            .ToList();
    }

    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(zapis => zapis.DataZapisu)
            .Take(3)
            .Select(zapis => $"{zapis.DataZapisu:yyyy-MM-dd} | StudentId={zapis.StudentId} | PrzedmiotId={zapis.PrzedmiotId}");
    }

    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return DaneUczelni.Przedmioty
            .OrderBy(przedmiot => przedmiot.Nazwa)
            .Skip(2)
            .Take(2)
            .Select(przedmiot => $"{przedmiot.Nazwa} | {przedmiot.Kategoria}");
    }

    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student.Imie, student.Nazwisko, zapis.DataZapisu })
            .OrderBy(x => x.Nazwisko)
            .ThenBy(x => x.Imie)
            .ThenBy(x => x.DataZapisu)
            .Select(x => $"{x.Imie} {x.Nazwisko} | {x.DataZapisu:yyyy-MM-dd}");
    }

    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        var przedmiotyById = DaneUczelni.Przedmioty.ToDictionary(przedmiot => przedmiot.Id);

        return DaneUczelni.Studenci
            .SelectMany(
                student => DaneUczelni.Zapisy.Where(zapis => zapis.StudentId == student.Id),
                (student, zapis) => new
                {
                    student.Imie,
                    student.Nazwisko,
                    NazwaPrzedmiotu = przedmiotyById[zapis.PrzedmiotId].Nazwa
                })
            .OrderBy(x => x.Nazwisko)
            .ThenBy(x => x.Imie)
            .ThenBy(x => x.NazwaPrzedmiotu)
            .Select(x => $"{x.Imie} {x.Nazwisko} | {x.NazwaPrzedmiotu}");
    }

    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Przedmioty,
                zapis => zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (zapis, przedmiot) => przedmiot.Nazwa)
            .GroupBy(nazwa => nazwa)
            .OrderBy(group => group.Key)
            .Select(group => $"{group.Key} | {group.Count()}");
    }

    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(zapis => zapis.OcenaKoncowa.HasValue)
            .Join(
                DaneUczelni.Przedmioty,
                zapis => zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (zapis, przedmiot) => new { przedmiot.Nazwa, Ocena = zapis.OcenaKoncowa!.Value })
            .GroupBy(x => x.Nazwa)
            .OrderBy(group => group.Key)
            .Select(group => $"{group.Key} | {group.Average(x => x.Ocena).ToString("0.00", CultureInfo.InvariantCulture)}");
    }

    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmioty) => new { prowadzacy.Imie, prowadzacy.Nazwisko, Liczba = przedmioty.Count() })
            .OrderBy(x => x.Nazwisko)
            .ThenBy(x => x.Imie)
            .Select(x => $"{x.Imie} {x.Nazwisko} | {x.Liczba}");
    }

    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa.HasValue),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student.Imie, student.Nazwisko, Ocena = zapis.OcenaKoncowa!.Value })
            .GroupBy(x => new { x.Imie, x.Nazwisko })
            .OrderBy(group => group.Key.Nazwisko)
            .ThenBy(group => group.Key.Imie)
            .Select(group => $"{group.Key.Imie} {group.Key.Nazwisko} | {group.Max(x => x.Ocena).ToString("0.00", CultureInfo.InvariantCulture)}");
    }

    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student.Imie, student.Nazwisko })
            .GroupBy(x => new { x.Imie, x.Nazwisko })
            .Where(group => group.Count() > 1)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key.Nazwisko)
            .ThenBy(group => group.Key.Imie)
            .Select(group => $"{group.Key.Imie} {group.Key.Nazwisko} | {group.Count()}");
    }

    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(przedmiot => przedmiot.DataStartu.Year == 2026 && przedmiot.DataStartu.Month == 4)
            .Join(
                DaneUczelni.Zapisy,
                przedmiot => przedmiot.Id,
                zapis => zapis.PrzedmiotId,
                (przedmiot, zapis) => new { przedmiot.Nazwa, zapis.OcenaKoncowa })
            .GroupBy(x => x.Nazwa)
            .Where(group => group.All(x => x.OcenaKoncowa is null))
            .OrderBy(group => group.Key)
            .Select(group => group.Key);
    }

    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmioty) => new
                {
                    prowadzacy.Imie,
                    prowadzacy.Nazwisko,
                    Oceny = przedmioty
                        .SelectMany(przedmiot => DaneUczelni.Zapisy
                            .Where(zapis => zapis.PrzedmiotId == przedmiot.Id && zapis.OcenaKoncowa.HasValue)
                            .Select(zapis => zapis.OcenaKoncowa!.Value))
                        .ToList()
                })
            .OrderBy(x => x.Nazwisko)
            .ThenBy(x => x.Imie)
            .Select(x => x.Oceny.Any()
                ? $"{x.Imie} {x.Nazwisko} | {x.Oceny.Average().ToString("0.00", CultureInfo.InvariantCulture)}"
                : $"{x.Imie} {x.Nazwisko} | brak ocen");
    }

    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student.Miasto })
            .GroupBy(x => x.Miasto)
            .Select(group => new { Miasto = group.Key, Liczba = group.Count() })
            .OrderByDescending(x => x.Liczba)
            .ThenBy(x => x.Miasto)
            .Select(x => $"{x.Miasto} | {x.Liczba}");
    }
}
