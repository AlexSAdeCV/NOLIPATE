namespace Nolipate.Core
{
    /// <summary>
    /// M5 · Estado de la partida (sección 9.3): posiciones, color activo, dado, seises,
    /// bono pendiente, tirada extra y ganador. Las transiciones las aplica M4 sobre una copia;
    /// el intérprete confirma la copia solo si la jugada completa es legal.
    /// </summary>
    public class M5_Estado
    {
        public M5_Estado(IEnumerable<char>? jugadores = null)
        {
            Jugadores = jugadores?.ToList() ?? new List<char> { 'A', 'Z' };
            if (Jugadores.Count < 2 || Jugadores.Count > 4 || Jugadores.Distinct().Count() != Jugadores.Count
                || Jugadores.Any(c => !Constantes.Colores.Contains(c)))
                throw new ArgumentException("Se necesitan de 2 a 4 colores distintos entre A, Z, R y V.", nameof(jugadores));

            RondaActual = 1;
            foreach (char color in Jugadores)
                for (int i = 1; i <= 4; i++)
                    Fichas[$"{color}{i}"] = "c";
        }

        public List<char> Jugadores { get; }
        public int TurnoIndex { get; set; }
        public int RondaActual { get; set; }
        public int? DadoPublicado { get; set; }
        public int SeisesConsecutivos { get; set; }
        public int? BonoPendiente { get; set; }
        public bool TiradaExtra { get; set; }
        public char? Ganador { get; set; }

        /// <summary>Lanzamientos consumidos del dado cuando se tomó este estado (para Deshacer).</summary>
        public int PosicionDado { get; set; }

        /// <summary>Se incrementa con cada cambio confirmado; sirve para rechazar entradas atrasadas.</summary>
        public int Version { get; set; }

        /// <summary>Mapa de fichas: "A1" → "c", "5", "p3" o "m".</summary>
        public Dictionary<string, string> Fichas { get; private set; } = new();

        public char ColorActivo => Jugadores[TurnoIndex];

        /// <summary>Índice de ocupación: fichas que hay en una posición.</summary>
        public List<string> ObtenerOcupacion(string posicion) =>
            Fichas.Where(f => f.Value == posicion).Select(f => f.Key).OrderBy(f => f).ToList();

        public int FichasEnMeta(char color) =>
            Fichas.Count(f => f.Key[0] == color && f.Value == "m");

        /// <summary>Dos fichas del mismo color en una casilla del circuito.</summary>
        public bool HayBarrera(string posicion)
        {
            if (!Constantes.EsCasillaCircuito(posicion)) return false;
            var ocupantes = ObtenerOcupacion(posicion);
            return ocupantes.Count == 2 && ocupantes[0][0] == ocupantes[1][0];
        }

        public M5_Estado Clonar() => new(Jugadores)
        {
            TurnoIndex = TurnoIndex,
            RondaActual = RondaActual,
            DadoPublicado = DadoPublicado,
            SeisesConsecutivos = SeisesConsecutivos,
            BonoPendiente = BonoPendiente,
            TiradaExtra = TiradaExtra,
            Ganador = Ganador,
            PosicionDado = PosicionDado,
            Version = Version,
            Fichas = new Dictionary<string, string>(Fichas)
        };
    }
}
