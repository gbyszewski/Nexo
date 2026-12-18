#pragma warning disable IDE0130
#pragma warning disable CA2211

namespace WZSkanowanie;

//  NEXO SKANOWANIE WZ (WINDOWS GUI)
//  (C)2026/27 CODEDEPLOY GRZEGORZ BYSZEWSKI

using System.Data;
using System.Reflection;

//  KLASA ODPOWIEDZIALNA ZA PRZECHOWYWANIE I WCZYTANIE KONFIGURACJI POŁĄCZEŃ

public class Konfiguracja
{

  //  DEKLRACJA TYPU DANYCH DLA KONFIGURACJI

  public class TypKonfiguracja
  {
    public string? NexoSerwer { get; set; }
    public string? NexoBaza { get; set; }
    public string? NexoLogin { get; set; }
    public string? NexoHaslo { get; set; }
  }

  //  ZMIENNA DO PRZECHOWYWANIA KONFIUGRACJI W PAMIĘCI

  public static TypKonfiguracja Dane = new();

  //  ŚCIEŻKA DO PLIKU Z KONFIGURACJĄ

  public static readonly string Sciezka = Path.Combine(Environment.CurrentDirectory, "KonfiguracjaWZS.xml");

  //  TWORZYMY PUSTY PLIK DO WYPEŁNIENIA DANYMI DO POŁĄCZEŃ

  public static async Task UtworzPlikKonfiguracji()
  {

    //  UTWORZENIE PRZYKŁADOWEGO PLIKU XML

    DataTable Tabela = new("Konfiguracja");
    foreach (PropertyInfo Wlasciwosc in typeof(TypKonfiguracja).GetProperties())
      Tabela.Columns.Add(Wlasciwosc.Name, typeof(string));
    Tabela.Rows.Add("?", "?", "?", "?");

    //  JEŚLI JEST TO NIC A JAK NIE ZAPISUJEMY

    if (File.Exists(Sciezka))
    {

      Console.WriteLine("○ Plik Indeks.xml już instnieje");
      Environment.Exit(0);

    }
    else
    {

      Tabela.WriteXml(Sciezka);

    }

    //  KONIEC ZADANIA

    await Task.CompletedTask;

  }

  //  WCZYTANIE INDEKSU STRON STATYCZNYCH

  public static async Task<TypKonfiguracja> WczytajKonfiguracje()
  {

    //  ODTWORZENIE STRUKTURY KOLUMN

    DataTable KonfiguracjaXml = new("Konfiguracja");
    foreach (PropertyInfo Wlasciwosc in typeof(TypKonfiguracja).GetProperties())
      KonfiguracjaXml.Columns.Add(Wlasciwosc.Name, typeof(string));

    //  PRÓBA WCZYTAANIA PLIKU

    if (!File.Exists(Sciezka))
    {

      Console.WriteLine("Brak pliku z komnfiguracją, generuję pusty!");
      await UtworzPlikKonfiguracji();
      Environment.Exit(0);

    }
    else
    {

      KonfiguracjaXml.ReadXml(Sciezka);
      Console.WriteLine("Wczytałem konfiguracje poprawnie.");
      // Komunikat.TrescDoWyswietlenia = "Wczytałem konfiguracje";

    }

    //  PRZYGOTOWANIE DANYCH DO ZWROTU

    TypKonfiguracja ZwrotKonfiguracja = new()
    {
      NexoSerwer = KonfiguracjaXml.Rows[0]["NexoSerwer"].ToString(),
      NexoBaza = KonfiguracjaXml.Rows[0]["NexoBaza"].ToString(),
      NexoHaslo = KonfiguracjaXml.Rows[0]["NexoHaslo"].ToString(),
      NexoLogin = KonfiguracjaXml.Rows[0]["NexoLogin"].ToString()
    };

    //  ZWROT POBRANYCH DANYCH Z PLIKU XML (LUB PUSTY)

    return await Task.FromResult(ZwrotKonfiguracja);

  }

}

#pragma warning restore CA2211
#pragma warning restore IDE0130