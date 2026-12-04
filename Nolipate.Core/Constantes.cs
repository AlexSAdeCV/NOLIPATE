namespace Nolipate.Core
{
    /// <summary>
    /// Datos fijos del tablero y del alfabeto de NLPT (secciones 1.5 y 14 del documento).
    /// </summary>
    public static class Constantes
    {
        /// <summary>Alfabeto Σ de 27 caracteres: A Z R V · d b c p m · 0-9 · - x = ! * # . · espacio.</summary>
        public static readonly HashSet<char> Alfabeto = new()
        {
            'A', 'Z', 'R', 'V',
            'd', 'b', 'c', 'p', 'm',
            '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
            '-', 'x', '=', '!', '*', '#', '.', ' '
        };

        /// <summary>Colores en el orden por defecto: amarillo, azul, rojo y verde.</summary>
        public static readonly char[] Colores = { 'A', 'Z', 'R', 'V' };

        public const int CasillasCircuito = 68;
        public const int CasillasPasillo = 7;

        /// <summary>Casillas seguras H (regla 6).</summary>
        public static readonly HashSet<int> CasillasSeguras = new()
        {
            5, 12, 17, 22, 29, 34, 39, 46, 51, 56, 63, 68
        };

        /// <summary>Casilla de salida de cada color (regla 2).</summary>
        public static readonly Dictionary<char, int> CasillasSalida = new()
        {
            { 'A', 5 }, { 'Z', 22 }, { 'R', 39 }, { 'V', 56 }
        };

        /// <summary>Última casilla del circuito antes de entrar al pasillo propio (regla 8).</summary>
        public static readonly Dictionary<char, int> EntradasPasillo = new()
        {
            { 'A', 68 }, { 'Z', 17 }, { 'R', 34 }, { 'V', 51 }
        };

        public static string NombreColor(char color) => color switch
        {
            'A' => "Amarillo",
            'Z' => "Azul",
            'R' => "Rojo",
            'V' => "Verde",
            _ => color.ToString()
        };

        public static bool EsCasillaCircuito(string posicion) =>
            int.TryParse(posicion, out int n) && n >= 1 && n <= CasillasCircuito;

        public static bool EsSegura(string posicion) =>
            int.TryParse(posicion, out int n) && CasillasSeguras.Contains(n);

        public static bool EsPasillo(string posicion) => posicion.Length == 2 && posicion[0] == 'p';
    }
}
