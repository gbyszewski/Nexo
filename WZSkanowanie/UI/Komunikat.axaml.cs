using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace WZSkanowanie;

public partial class Komunikat : Window
{

  public readonly static string TrescDoWyswietlenia = "";
  
  public Komunikat()
  {
    InitializeComponent();
  }

  public Komunikat(string Wiadomosc) : this()
  {
    TrescKomunikatu.Text = Wiadomosc;
  }

  private void OnOkClick(object? Wysylajacy, RoutedEventArgs Zdarzenie)
  {
    Close();
  }

}