namespace Nolipate.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Navegacion());
        }
    }

    /// <summary>Alterna entre las pantallas: menú de nueva partida → juego → (victoria) → menú.</summary>
    internal sealed class Navegacion : ApplicationContext
    {
        public Navegacion() => MostrarMenu(null);

        private void MostrarMenu(ConfiguracionPartida? anterior)
        {
            var menu = new FormMenu(anterior);
            menu.FormClosed += (_, _) =>
            {
                if (menu.Configuracion != null) MostrarJuego(menu.Configuracion);
                else ExitThread();
            };
            MainForm = menu;
            menu.Show();
        }

        private void MostrarJuego(ConfiguracionPartida config)
        {
            var juego = new FormJuego(config);
            juego.FormClosed += (_, _) =>
            {
                if (juego.VolverAlMenu) MostrarMenu(juego.Configuracion);
                else ExitThread();
            };
            MainForm = juego;
            juego.Show();
        }
    }
}
