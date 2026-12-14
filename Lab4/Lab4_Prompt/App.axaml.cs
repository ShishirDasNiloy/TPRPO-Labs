// Класс приложения 
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Lab4_Prompt;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    // Открываем главное окно 
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new Form1();

        base.OnFrameworkInitializationCompleted();
    }
}