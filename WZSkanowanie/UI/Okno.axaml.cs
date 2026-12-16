#pragma warning disable IDE0130

namespace WZSkanowanie;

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

  }

}

#pragma warning restore IDE0130