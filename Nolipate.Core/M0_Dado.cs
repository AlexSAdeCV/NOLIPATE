namespace Nolipate.Core
{
    /// <summary>
    /// M0 · Dado. Genera y conserva el resultado asociado al turno.
    /// Los valores generados se guardan en una secuencia: si se deshace una jugada, los
    /// lanzamientos posteriores se repiten igual, de modo que Deshacer no sirve para cambiar el azar.
    /// </summary>
    public class M0_Dado
    {
        private readonly Random _rng;
        private readonly List<int> _secuencia = new();
        private int? _forzado;

        public M0_Dado(int? semilla = null)
        {
            _rng = semilla.HasValue ? new Random(semilla.Value) : new Random();
        }

        /// <summary>Cantidad de lanzamientos consumidos de la secuencia.</summary>
        public int Posicion { get; private set; }

        /// <summary>Publica un nuevo valor para el color activo. No lanza si hay bono pendiente o ganador.</summary>
        public int? Lanzar(M5_Estado estado)
        {
            if (estado.Ganador.HasValue || estado.BonoPendiente.HasValue)
                return null;

            int valor;
            if (_forzado.HasValue)
            {
                valor = _forzado.Value;
                _forzado = null;
                if (Posicion < _secuencia.Count)
                    _secuencia.RemoveRange(Posicion, _secuencia.Count - Posicion);
                _secuencia.Add(valor);
            }
            else if (Posicion < _secuencia.Count)
            {
                valor = _secuencia[Posicion];
            }
            else
            {
                valor = _rng.Next(1, 7);
                _secuencia.Add(valor);
            }

            Posicion++;
            estado.DadoPublicado = valor;
            estado.PosicionDado = Posicion;
            if (valor == 6)
                estado.SeisesConsecutivos++;

            return valor;
        }

        /// <summary>Hace que el próximo lanzamiento valga <paramref name="valor"/> (solo para pruebas).</summary>
        public void Forzar(int valor)
        {
            if (valor < 1 || valor > 6)
                throw new ArgumentOutOfRangeException(nameof(valor), "El dado debe estar entre 1 y 6.");
            _forzado = valor;
        }

        /// <summary>Sustituye el valor ya publicado (solo para pruebas controladas).</summary>
        public void ReemplazarPublicado(M5_Estado estado, int valor)
        {
            if (valor < 1 || valor > 6)
                throw new ArgumentOutOfRangeException(nameof(valor), "El dado debe estar entre 1 y 6.");

            if (estado.DadoPublicado == 6) estado.SeisesConsecutivos--;
            if (Posicion > 0 && Posicion <= _secuencia.Count)
                _secuencia[Posicion - 1] = valor;
            estado.DadoPublicado = valor;
            if (valor == 6) estado.SeisesConsecutivos++;
        }

        /// <summary>Regresa la secuencia al punto guardado en un estado anterior (Deshacer).</summary>
        public void Restaurar(int posicion)
        {
            Posicion = Math.Clamp(posicion, 0, _secuencia.Count);
        }
    }
}
