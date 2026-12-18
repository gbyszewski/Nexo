namespace WZSkanowanie;

using System.Collections.ObjectModel;
using Avalonia;

//  NEXO SKANOWANIE WZ (WINDOWS GUI)
//  (C)2026/27 CODEDEPLOY GRZEGORZ BYSZEWSKI

using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.VisualTree;

//  KLASA ODPOWIEDZIALNA ZA OKNO GŁÓWNE

public partial class Okno : Window
{

  //  INICJALIZACJA OKNA GŁÓWNEGO

  public Okno()
  {

    InitializeComponent();

    //  WSTAWIENIE IKONKI DO OKIENKA

    Uri AdresIkony =
      new($"avares://{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}/Assets/Ikona.ico");
    Icon = new WindowIcon(AssetLoader.Open(AdresIkony));

    // if (!string.IsNullOrEmpty(Komunikat.TrescDoWyswietlenia))
    //   new Komunikat(Komunikat.TrescDoWyswietlenia).Show();

    //  DODANIE ZDARZEŃ KLINIĘCIE W TABLEVIEW

    ListaDokumentow.AddHandler(PointerPressedEvent, ListaDokumentowKlik, RoutingStrategies.Tunnel);
    // ListaDokumentow.Tapped += ListaDokumentow_PointerPressed;
    // ListaDokumentow.DoubleTapped += ListaDokumentow_DoubleTapped;

    //  ZDARZENIA WYWOŁYWANE PO ZAŁADOWANIU

    Loaded += async (_, _) =>
    {

      //  DODANIE LISTY OPERATORÓW DO SELECTA

      ListaOperatorow.ItemsSource = await WZTki.WczytajListeOperatorow();
      ListaOperatorow.SelectedIndex = 0;

      //  DODANIE LISTY MAGAZYNÓW DO SELECTA

      ListaMagazynow.ItemsSource = await WZTki.WczytajListeMagazynow();

      //  DODANIE DANYCH DO LISTY WZ

      ListaDokumentow.ItemsSource = await WZTki.WczytajListeWZ();

      // UKRYCIE EKRANU PROGRESU

      Progres.IsVisible = false;
      ListaDokumentow.Focus();

    };


  }

  private TableViewColumnHeader? ZaznaczonaKolumna;
  private string? ZaznaczonaKolumnaKolejnosc = "";

  private async void ListaDokumentowKlik(object? Wysylajacy, PointerPressedEventArgs Zdarzenie)
  {

    //  WŁĄCZENIE PROGRESU

    Progres.IsVisible = true;

    //  CZY KOLUMNA NAGŁÓWKA TABELI ZOSTAŁA KLIKNIĘTA3

    SolidColorBrush Zielony = new(Color.Parse("#7dffe3"));
    SolidColorBrush Niebieski = new(Color.Parse("#7fb7ff"));

    TableViewColumnHeader? Naglowek = ZnajdzNaglowekKolumny(Zdarzenie.Source);
    if (Naglowek != null)
    {

      //  ZMIANA KOLORU KOLUMNY I ODŚWIEŻENIE LISTY Z NOWYM SORTOWANIEM

      ZaznaczonaKolumna?.ClearValue(BackgroundProperty);
      string NazwaKolumny = Naglowek.Content?.ToString() ?? "";
      string Kolejnosc = ZaznaczonaKolumnaKolejnosc == "ASC" ? "DESC" : "ASC";
      Naglowek.Background = Kolejnosc == "ASC" ? Niebieski : Zielony;
      ZaznaczonaKolumna = Naglowek;
      ZaznaczonaKolumnaKolejnosc = Kolejnosc;
      ListaDokumentow.ItemsSource = await WZTki.WczytajListeWZ(NazwaKolumny, Kolejnosc);
      Progres.IsVisible = false;
      return;

    }

    //  CZY WIERSZ Z NUMEREM DOKUMENTU ZOSTAŁ KLIKNIĘTY


    WZTki.TypListaWZ? WierszDokument =
      ZnajdzDokument(Zdarzenie.Source) ?? ListaDokumentow.SelectedItem as WZTki.TypListaWZ;
    if (WierszDokument != null)
    {
      string? NumerPelny = WierszDokument.NumerWewnetrzny_PelnaSygnatura;
      new Komunikat(NumerPelny!).Show();
      Progres.IsVisible = false;
      return;
    }

    //  POZOSTAŁE NIE OBSŁUGIWANE KLIKNIĘCIA

    Progres.IsVisible = false;
    return;

  }

  private void ListaDokumentow_PointerPressed(object? sender, PointerPressedEventArgs e)
  {
    var header = ZnajdzNaglowekKolumny(e.Source);
    if (header != null)
    {
      var nazwaKolumny = header.Content?.ToString(); // np. "Numer", "Data", "Firma", "Brutto"
      Console.WriteLine($"PODWÓJNE: {nazwaKolumny}");
      return;
    }

    var dokument = ZnajdzDokument(e.Source) ?? ListaDokumentow.SelectedItem as WZTki.TypListaWZ;
    if (dokument == null) return;

    if (!ListaDokumentow.IsFocused)
      ListaDokumentow.Focus();

    if (e.ClickCount == 2)
    {
      var numer = dokument.NumerWewnetrzny_PelnaSygnatura;
      // akcja na dwuklik (np. otwarcie WZ)
      Console.WriteLine($"PODWÓJNE: {numer}");
      return;
    }

    // akcja na pojedyncze kliknięcie

    Console.WriteLine($"POJEDYŃCZE: {dokument.NumerWewnetrzny_PelnaSygnatura}");
  }

  private void ListaDokumentow_DoubleTapped(object? sender, TappedEventArgs e)
  {
    if (ListaDokumentow.SelectedItem is WZTki.TypListaWZ dokument)
    {
      var numer = dokument.NumerWewnetrzny_PelnaSygnatura;
      // tu akcja na dwuklik (np. otwarcie podglądu/szczegółów WZ)

      Console.WriteLine($"PODWÓJNE: {numer}");
    }
  }


  //  FUNKCJA DODATKOWA DO WYSZUKANIA NUMERU DOKUMENTU NA LIŚCIE

  private static WZTki.TypListaWZ? ZnajdzDokument(object? source)
  {

    if (source is not Visual visual) return null;
    while (visual != null)
    {
      if (visual is StyledElement se && se.DataContext is WZTki.TypListaWZ dokument) return dokument;
      visual = visual.GetVisualParent()!;
    }
    return null;

  }

  //  FUNKCJA DODATKOWA DO WYSZUKANIA NAZWY KLIKNIĘTEGO NAGŁOWKA

  private static TableViewColumnHeader? ZnajdzNaglowekKolumny(object? source)
  {

    if (source is not Visual visual) return null;
    while (visual != null)
    {
      if (visual is TableViewColumnHeader header) return header;
      visual = visual.GetVisualParent()!;
    }
    return null;

  }

}