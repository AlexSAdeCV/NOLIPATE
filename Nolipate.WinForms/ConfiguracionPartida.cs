namespace Nolipate.WinForms
{
    /// <summary>Datos elegidos en el menú: colores en orden de juego y nombre de cada jugador.</summary>
    internal sealed record ConfiguracionPartida(List<char> Colores, Dictionary<char, string> Nombres);
}
