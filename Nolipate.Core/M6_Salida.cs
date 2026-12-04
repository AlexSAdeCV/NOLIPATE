using System.Text;

namespace Nolipate.Core
{
    /// <summary>Una tirada aceptada, con la ronda y el color en que ocurrió.</summary>
    public record RegistroTirada(int Ronda, char Color, string Jugada);

    public class Estadisticas
    {
        public int Aceptadas { get; set; }
        public int Capturas { get; set; }
        public int RechazosLexicos { get; set; }
        public int RechazosSintacticos { get; set; }
        public int RechazosSemanticos { get; set; }
        public int Rechazadas => RechazosLexicos + RechazosSintacticos + RechazosSemanticos;

        public Estadisticas Clonar() => (Estadisticas)MemberwiseClone();
    }

    /// <summary>
    /// M6 · Salida. Acumula la bitácora (solo jugadas aceptadas, en orden), la exporta a texto
    /// y mantiene la pila para deshacer. La interfaz (M1) la consulta para redibujar.
    /// </summary>
    public class M6_Salida
    {
        private readonly List<RegistroTirada> _tiradas = new();
        private readonly Stack<Instantanea> _pila = new();

        private record Instantanea(M5_Estado Estado, int CantidadTiradas, char? Cierre, int Capturas, int Aceptadas);

        public IReadOnlyList<RegistroTirada> Tiradas => _tiradas;
        public char? Cierre { get; private set; }
        public Estadisticas Estadisticas { get; } = new();
        public bool PuedeDeshacer => _pila.Count > 0;

        public void Registrar(int ronda, char color, string jugada) =>
            _tiradas.Add(new RegistroTirada(ronda, color, jugada));

        public void RegistrarCierre(char color) => Cierre = color;

        /// <summary>Guarda el estado previo a una jugada aceptada. Solo se conserva la última acción (sección 6).</summary>
        public void GuardarParaDeshacer(M5_Estado estadoPrevio)
        {
            _pila.Clear();
            _pila.Push(new Instantanea(estadoPrevio, _tiradas.Count, Cierre, Estadisticas.Capturas, Estadisticas.Aceptadas));
        }

        /// <summary>Quita la última acción de la bitácora y devuelve el estado anterior, o null si no hay.</summary>
        public M5_Estado? Deshacer()
        {
            if (_pila.Count == 0) return null;
            var s = _pila.Pop();
            _tiradas.RemoveRange(s.CantidadTiradas, _tiradas.Count - s.CantidadTiradas);
            Cierre = s.Cierre;
            Estadisticas.Capturas = s.Capturas;
            Estadisticas.Aceptadas = s.Aceptadas;
            return s.Estado;
        }

        public void Reiniciar()
        {
            _tiradas.Clear();
            _pila.Clear();
            Cierre = null;
            Estadisticas.Aceptadas = Estadisticas.Capturas = 0;
            Estadisticas.RechazosLexicos = Estadisticas.RechazosSintacticos = Estadisticas.RechazosSemanticos = 0;
        }

        /// <summary>Rondas agrupadas en turnos: ronda → [(color, [tiradas])].</summary>
        public List<(int Ronda, List<(char Color, List<string> Tiradas)> Turnos)> Agrupar()
        {
            var rondas = new List<(int, List<(char, List<string>)>)>();
            foreach (var t in _tiradas)
            {
                if (rondas.Count == 0 || rondas[^1].Item1 != t.Ronda)
                    rondas.Add((t.Ronda, new List<(char, List<string>)>()));
                var turnos = rondas[^1].Item2;
                if (turnos.Count == 0 || turnos[^1].Item1 != t.Color)
                    turnos.Add((t.Color, new List<string>()));
                turnos[^1].Item2.Add(t.Jugada);
            }
            return rondas;
        }

        /// <summary>Registro textual analizable desde &lt;REGISTRO&gt;: "1. A d5 A1 c-5 Z d3 *" … "# A".</summary>
        public string TextoRegistro()
        {
            var sb = new StringBuilder();
            foreach (var (ronda, turnos) in Agrupar())
            {
                sb.Append(ronda).Append('.');
                foreach (var (color, tiradas) in turnos)
                    sb.Append(' ').Append(color).Append(' ').Append(string.Join(" ", tiradas));
                sb.AppendLine();
            }
            if (Cierre.HasValue)
                sb.Append("# ").Append(Cierre.Value).AppendLine();
            return sb.ToString();
        }

        /// <summary>Guarda el registro en un archivo de texto. Contiene solo las acciones aceptadas,
        /// de modo que el archivo completo puede volver a analizarse desde &lt;REGISTRO&gt;.</summary>
        public void Exportar(string ruta)
        {
            using var w = new StreamWriter(ruta, false, new UTF8Encoding(false));
            w.Write(TextoRegistro());
        }
    }
}
