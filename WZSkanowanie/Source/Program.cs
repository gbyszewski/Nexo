namespace WZSkanowanie;

//  NEXO SKANOWANIE WZ (WINDOWS GUI)
//  (C)2026/27 CODEDEPLOY GRZEGORZ BYSZEWSKI

using System.Threading.Tasks;
using Avalonia;

//  GŁÓWNA KLASA CAŁEGO PROGRAMU

public class Program
{

  //  GŁÓWNA FUNKCJA PROGRAMU

  public async static Task Main()
  {

    //  WCZYTUJEMY KONFIGURACJĘ Z DANYMI DO POŁĄCZENIA

    Konfiguracja.Dane = await Konfiguracja.WczytajKonfiguracje();

    //  URUCHAMIAMY APLIKACJĘ OKIENKOWĄ AVALONIAUI

    await Task.Run(() =>
      AppBuilder
        .Configure<Aplikacja>()
        .UsePlatformDetect().With(new SkiaOptions { MaxGpuResourceSizeBytes = 256 * 1024 * 1024 })
        .LogToTrace()
        .StartWithClassicDesktopLifetime([]));

    //  ZAKOŃCZENIE FUNKCJI GŁÓWNEJ

    await Task.CompletedTask;

  }

}