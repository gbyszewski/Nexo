#pragma warning disable IDE0130
#pragma warning disable CA2211

namespace WZSkanowanie;

//  NARZEDZIA DO PRZENOSZENIA ZAMÓWIEŃ Z B2B DO NEXO
//  (C)2026, CODEDEPLOY GRZEGORZ BYSZEWSKI

using System.Data;
using Microsoft.Data.SqlClient;

//  KLASA ODPOWIEDZIALNA ZA POŁĄCZENIE Z BAZĄ DANYCH

public class Baza
{

  //  ZAPYTANIE DO BAZY MS SQL ZE ZWROTEM DATATABLE

  public static DataTable Zapytanie(string Sql)
  {

    //  TWORZYMY CIĄG DO POŁĄCZENIA DO BAZY

    SqlConnectionStringBuilder BudujPolaczenie = new()
    {
      DataSource = Konfiguracja.Dane.NexoSerwer,
      InitialCatalog = Konfiguracja.Dane.NexoBaza,
      UserID = Konfiguracja.Dane.NexoLogin,
      Password = Konfiguracja.Dane.NexoHaslo,
      TrustServerCertificate = true,
      Encrypt = false
    };

    SqlConnection Polaczenie = new();

    //  PRÓBA BUDOWANIA POŁĄCZENIA

    try
    {

      Polaczenie = new(BudujPolaczenie.ConnectionString);

    }
    catch
    {

      Console.WriteLine("BŁĄD DANYCH DO POŁĄCZENIA Z BAZĄ");

    }

    //  NAWIĄZANIE POŁĄCZENIA Z WYKONANIEM POLECENIA


    Polaczenie.Open();
    SqlCommand Polecenie = new(Sql, Polaczenie);


    SqlDataAdapter Adapter = new(Polecenie);
    DataTable Odpowiedz = new();
    Adapter.Fill(Odpowiedz);

    return Odpowiedz;

  }

}