namespace WZSkanowanie;

using System.Collections.ObjectModel;

//  NEXO SKANOWANIE WZ (WINDOWS GUI)
//  (C)2026/27 CODEDEPLOY GRZEGORZ BYSZEWSKI

using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

//  KLASA ODPOWIEDZIALNA ZA OKNO GŁÓWNE

public partial class Okno : Window
{

  //  INICJALIZACJA OKNA GŁÓWNEGO

  public Okno()
  {

    InitializeComponent();

    Uri AdresIkony =
      new($"avares://{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}/Assets/Ikona.ico");
    Icon = new WindowIcon(AssetLoader.Open(AdresIkony));

    if (!string.IsNullOrEmpty(Komunikat.TrescDoWyswietlenia))
      new Komunikat(Komunikat.TrescDoWyswietlenia).Show();

    Loaded += async (_, _) =>
    {
      ListaOperatorow.ItemsSource = await WZTki.WczytajListeOperatorow();
      ListaOperatorow.SelectedIndex = 0;
      ListaDokumentow.ItemsSource = await WZTki.WczytajListeWZ();
      ListaMagazynow.ItemsSource = await WZTki.WczytajListeMagazynow();
      Progres.IsVisible = false;
    };

  }

}