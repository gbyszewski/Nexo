#pragma warning disable IDE0130

namespace WZSkanowanie;

//  NARZEDZIA DO PRZENOSZENIA ZAMÓWIEŃ Z B2B DO NEXO
//  (C)2026, CODEDEPLOY GRZEGORZ BYSZEWSKI

using Microsoft.Data.SqlClient;
using Dapper;

//  KLASA ODPOWIEDZIALNA ZA CZYTANIE DANYCH Z BAZY MSSQL

public class Baza
{

  //  USTAWIANIE CONNECTION STRING DO BAZY

  private static string BudujConnectionString()
  {

    SqlConnectionStringBuilder Budowniczy = new()
    {
      DataSource = Konfiguracja.Dane.NexoSerwer,
      InitialCatalog = Konfiguracja.Dane.NexoBaza,
      UserID = Konfiguracja.Dane.NexoLogin,
      Password = Konfiguracja.Dane.NexoHaslo,
      Pooling = true,
      MinPoolSize = 30,
      MaxPoolSize = 300,
      Encrypt = false,
      TrustServerCertificate = true,
      PacketSize = 32767,
      ConnectTimeout = 15
    };

    //  ZWROTT SPARAMETRYZOWANEGO CONNECTION STRIN

    return Budowniczy.ConnectionString;

  }

  //  ZMIENNA DO PRZECHOWYWANIA DANYCH DO POŁĄCZENIA

  private static readonly string CiagPolaczenia = BudujConnectionString();

  //  BAZA ZAPYTANIE ZE ZWROTEM DO WSKAZANEGO TYPU

  public static async Task<List<Typ>> Zapytanie<Typ>(string Sql)
  {

    try
    {

      SqlConnection Polaczenie = new(CiagPolaczenia);
      IEnumerable<Typ> Wynik = await Polaczenie.QueryAsync<Typ>(Sql);
      return [.. Wynik];

    }
    catch (Exception Wyjatek)
    {

      Console.WriteLine("Błąd: " + Wyjatek.Message);
      return [];

    }

  }

  //  BAZA ZAPYTANIE ZE ZWROTEM DO OBJEKT

  public static async Task Dzialanie(string Sql)
  {

    try
    {

      SqlConnection Polaczenie = new(CiagPolaczenia);
      var Wynik = await Polaczenie.ExecuteAsync(Sql, commandTimeout: 30);
      await Task.CompletedTask;

    }
    catch (Exception Wyjatek)
    {

      Console.WriteLine("Błąd: " + Wyjatek.Message);
      await Task.CompletedTask;

    }

  }

}

#pragma warning restore IDE0130