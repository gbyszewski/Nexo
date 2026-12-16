#pragma warning disable IDE0130

namespace WZSkanowanie;

//  NEXO SKANOWANIE WZ (WINDOWS GUI)
//  (C)2026/27 CODEDEPLOY GRZEGORZ BYSZEWSKI

using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.ApplicationLifetimes;

//  APLIKACJA OKIENKOWA

public partial class Aplikacja : Application
{

  //  INICJALIZACJA APLIKACJI (Aplikacja.axaml)

  public override void Initialize()
  {
    AvaloniaXamlLoader.Load(this);
  }

  //  ZDARZENIE PO ZAINICJOWANIU

  public override void OnFrameworkInitializationCompleted()
  {

    //  ODPALENIE OKNA GŁOWNEGO (Okno.axaml)

    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {

      desktop.MainWindow = new Okno();

    }

    base.OnFrameworkInitializationCompleted();

  }

}

#pragma warning restore IDE0130