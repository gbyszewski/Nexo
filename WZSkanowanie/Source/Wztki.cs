namespace WZSkanowanie;

//  NEXO SKANOWANIE WZ (WINDOWS GUI)
//  (C)2026/27 CODEDEPLOY GRZEGORZ BYSZEWSKI

//  KLASA ODPOWIEDZIALNA ZA GENEROWANIE EKRANU Z LISTĄ WZ

public class WZTki
{

  //  DEKLRACJA TYPU LISTY WZ

  public class TypListaWZ
  {
    public DateTime DataWprowadzenia { get; set; }
    public string? NumerWewnetrzny_PelnaSygnatura { get; set; }
    public string? NazwaSkrocona { get; set; }
    public decimal Wartosc_BruttoPoRabacie { get; set; }
    public string? Status { get; set; }
  }

  //  POBRANIE Z BAZY LISTY WZ

  public static async Task<List<TypListaWZ>> WczytajListeWZ(string Kolumna = "", string Kolejnosc = "ASC")
  {

    //  TODO :
    //  DATA Z GODZ.
    //  KONTRAHENT NAZWA
    //  STATUS (FLAGA)
    //  OPERATOR
    //  ZAKOŃCZENIE I ROZPOCZĘCIE

    //  KOLEJNOŚĆ ZALEŻNIE OD ZAZNACZONEJ KOLUMNY

    string KolejnoscSql = "";
    if (!string.IsNullOrEmpty(Kolumna))
    {
      if (Kolumna == "Data") KolejnoscSql = "ORDER BY DataWprowadzenia " + Kolejnosc;
      if (Kolumna == "Numer") KolejnoscSql = "ORDER BY NumerWewnetrzny_PelnaSygnatura " + Kolejnosc;
      if (Kolumna == "Firma") KolejnoscSql = "ORDER BY NazwaSkrocona " + Kolejnosc;
      if (Kolumna == "Brutto") KolejnoscSql = "ORDER BY Wartosc_BruttoPoRabacie " + Kolejnosc;
      if (Kolumna == "Status") KolejnoscSql = "ORDER BY Status " + Kolejnosc;
    }

    //  POBRANIE DANYCH Z BAZY NEXO

    List<TypListaWZ> ListaWZ = await Baza.Zapytanie<TypListaWZ>($"""
      SELECT 
        d.[DataWprowadzenia],
        d.[NumerWewnetrzny_PelnaSygnatura],
        p.[NazwaSkrocona],
        d.[Wartosc_BruttoPoRabacie],
        'Nieskompletowana' AS [Status]
      FROM [Nexo_BIZNES].[ModelDanychContainer].[Dokumenty] d
      INNER JOIN [Nexo_BIZNES].[ModelDanychContainer].[Podmioty] p ON p.[id] = d.[PodmiotId]
      WHERE d.Symbol = 'WZ'
      {KolejnoscSql};
    """);

    //  ZWROT LISTY WZ

    return [.. ListaWZ];

  }

  //  DEKLARACJA TYPU LISTY OPERATORÓW

  public class TypListaOperatorow
  {
    public string? Sygnatura { get; set; }
    public string? Nazwa { get; set; }
  }

  //  POBRANIE Z BAZY LISTY OPERATORÓW

  public static async Task<List<TypListaOperatorow>> WczytajListeOperatorow()
  {

    //  POBRANIE DANYCH Z BAZY NEXO

    List<TypListaOperatorow> ListaOperatorow = await Baza.Zapytanie<TypListaOperatorow>("""
      SELECT
        'WYB' as [Sygnatura], 'Wybierz...' AS [Nazwa]
      UNION ALL
      SELECT 
        [Sygnatura], [Nazwa]
      FROM 
        [ModelDanychContainer].[Uzytkownicy];
    """);

    //  ZWROT LISTY OPERATORÓW

    return [.. ListaOperatorow];

  }

  //  DEKLARACJA TYPU LISTY MAGAZYNÓW

  public class TypListaMagazynow
  {
    public string? Symbol { get; set; }
    public string? Nazwa { get; set; }
  }

  //  POBRANIE Z BAZY LISTY MAGAZYNÓW

  public static async Task<List<TypListaMagazynow>> WczytajListeMagazynow()
  {

    //  POBRANIE DANYCH Z BAZY

    List<TypListaMagazynow> ListaMagazynow = await Baza.Zapytanie<TypListaMagazynow>("""
      SELECT 
        [Nazwa],
        [Symbol]
      FROM [Nexo_BIZNES].[ModelDanychContainer].[Magazyny];
    """);

    //  ZWROT LISTY MAGAZYNÓW

    return [.. ListaMagazynow];

  }

}