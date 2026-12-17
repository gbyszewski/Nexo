namespace WZSkanowanie;


public class WZTki
{

  public class TypListaWZ
  {
    public DateTime DataWprowadzenia { get; set; }
    public string? NumerWewnetrzny_PelnaSygnatura { get; set; }
    public string? NazwaSkrocona { get; set; }
    public decimal Wartosc_BruttoPoRabacie { get; set; }
  }

  public static async Task<List<TypListaWZ>> WczytajListeWZ()
  {

    //  DATA Z GODZ.
    //  KONTRAHENT NAZWA
    //  STATUS (FLAGA)
    //  OPERATOR
    //  ZAKOŃCZENIE I ROZPOCZĘCIE


    List<TypListaWZ> ListaWZ = await Baza.Zapytanie<TypListaWZ>("""
      SELECT 
        d.[DataWprowadzenia],
        d.[NumerWewnetrzny_PelnaSygnatura],
        p.[NazwaSkrocona],
        d.[Wartosc_BruttoPoRabacie]
      FROM [Nexo_BIZNES].[ModelDanychContainer].[Dokumenty] d
      INNER JOIN [Nexo_BIZNES].[ModelDanychContainer].[Podmioty] p ON p.[id] = d.[PodmiotId]
      WHERE d.Symbol = 'WZ';
    """);

    return [.. ListaWZ];

  }

  public class TypListaOperatorow
  {
    public string? Sygnatura { get; set; }
    public string? Nazwa { get; set; }
  }

  public static async Task<List<TypListaOperatorow>> WczytajListeOperatorow()
  {

    List<TypListaOperatorow> ListaOperatorow = await Baza.Zapytanie<TypListaOperatorow>("""
      SELECT
        'WYB' as [Sygnatura], 'Wybierz...' AS [Nazwa]
      UNION ALL
      SELECT 
        [Sygnatura], [Nazwa]
      FROM 
        [ModelDanychContainer].[Uzytkownicy];
    """);

    return [.. ListaOperatorow];

  }

  public class TypListaMagazynow
  {
    public string? Symbol { get; set; }
    public string? Nazwa { get; set; }
  }

  public static async Task<List<TypListaMagazynow>> WczytajListeMagazynow()
  {

    List<TypListaMagazynow> ListaMagazynow = await Baza.Zapytanie<TypListaMagazynow>("""
      SELECT 
        [Nazwa],
        [Symbol]
      FROM [Nexo_BIZNES].[ModelDanychContainer].[Magazyny];
    """);

    return [.. ListaMagazynow];
  }

}