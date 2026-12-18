using Microsoft.Extensions.Logging;

namespace examen_3
{
    /// <summary>
    /// Classe de démarrage et de configuration principale de l'application .NET MAUI.
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// Crée et configure l'instance principale de l'application (polices, journalisation).
        /// </summary>
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            // Enregistrement de l'application principale et des polices d'écriture
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            // Activation des journaux de débogage uniquement en mode DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}