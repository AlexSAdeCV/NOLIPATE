namespace Nolipate.Core
{
    public enum Fase { Lexica, Sintactica, Semantica }

    /// <summary>Resultado de una fase para el panel «Análisis de la jugada».</summary>
    public class ResultadoFase
    {
        /// <summary>true = ✔, false = ✖, null = no se evaluó porque falló una fase anterior.</summary>
        public bool? Exito { get; init; }
        public string Detalle { get; init; } = string.Empty;

        public static ResultadoFase NoEvaluada { get; } = new() { Exito = null, Detalle = "No evaluada" };
    }

    /// <summary>Salida de ProcesarJugada: aceptación o diagnóstico por fase.</summary>
    public class ResultadoJugada
    {
        public string Entrada { get; init; } = string.Empty;
        public bool Aceptada { get; init; }

        /// <summary>La entrada se escribió sobre una versión anterior del estado y se rechazó sin analizarla.</summary>
        public bool Atrasada { get; init; }

        public Fase? FaseFallida { get; init; }
        public int? PosicionError { get; init; }

        public ResultadoFase Lexico { get; init; } = ResultadoFase.NoEvaluada;
        public ResultadoFase Sintactico { get; init; } = ResultadoFase.NoEvaluada;
        public ResultadoFase Semantico { get; init; } = ResultadoFase.NoEvaluada;

        /// <summary>Texto del recuadro «Resultado».</summary>
        public string Mensaje { get; init; } = string.Empty;

        public string? JugadaRegistrada { get; init; }
        public TipoAccion? Accion { get; init; }
        public string? Ficha { get; init; }
        public IReadOnlyList<string> Ruta { get; init; } = Array.Empty<string>();
        public string? FichaCapturada { get; init; }

        /// <summary>Se publicó un dado nuevo como consecuencia de la jugada.</summary>
        public bool NuevoDado { get; init; }

        public char? Ganador { get; init; }

        /// <summary>Versión del estado después de procesar la entrada.</summary>
        public int Version { get; init; }
    }

    /// <summary>
    /// Núcleo del intérprete NOLIPATE. Implementa el contrato entre la interfaz y el núcleo
    /// (sección 9.1): ConsultarEstado, ProcesarJugada, Deshacer y ExportarHistorial.
    /// Une las fases M2 (léxico) → M3 (sintáctico) → M4 (semántico) → M5 (estado) → M6 (salida).
    /// </summary>
    public class Interprete
    {
        private readonly M6_Salida _salida = new();
        private M0_Dado _dado;
        private M5_Estado _estado;

        /// <param name="colores">Colores participantes en orden de juego (2 a 4).</param>
        /// <param name="semilla">Semilla opcional del dado, para reproducir partidas en las pruebas.</param>
        public Interprete(IEnumerable<char> colores, int? semilla = null)
        {
            _dado = new M0_Dado(semilla);
            _estado = new M5_Estado(colores);
            _dado.Lanzar(_estado);
        }

        public Estadisticas Estadisticas => _salida.Estadisticas;
        public IReadOnlyList<RegistroTirada> Bitacora => _salida.Tiradas;
        public char? Cierre => _salida.Cierre;
        public bool PuedeDeshacer => _salida.PuedeDeshacer;

        /// <summary>Copia del estado actual: posiciones, turno, dado publicado, bonos y ganador. No altera nada.</summary>
        public M5_Estado ConsultarEstado() => _estado.Clonar();

        /// <summary>Rondas, turnos y tiradas aceptadas (para la bitácora de la interfaz).</summary>
        public List<(int Ronda, List<(char Color, List<string> Tiradas)> Turnos)> BitacoraAgrupada() => _salida.Agrupar();

        public string TextoRegistro() => _salida.TextoRegistro();

        /// <summary>
        /// Analiza una entrada por fases y, si es legal, confirma juntos posiciones, recursos e historial.
        /// </summary>
        /// <param name="texto">Cadena NLPT escrita por el jugador.</param>
        /// <param name="version">Versión del estado que la interfaz mostraba al escribirla.</param>
        public ResultadoJugada ProcesarJugada(string texto, int version)
        {
            texto ??= string.Empty;

            if (version != _estado.Version)
                return new ResultadoJugada
                {
                    Entrada = texto,
                    Atrasada = true,
                    Mensaje = "La jugada se escribió sobre un estado anterior; se volvió a dibujar el tablero. Escríbela de nuevo.",
                    Version = _estado.Version
                };

            // Fase 1 · Léxico (M2)
            var lex = new M2_Lexico(texto).Analizar();
            if (lex.Tokens.Count == 1 && lex.EsValido)
                return Rechazo(texto, Fase.Sintactica, 1,
                    new ResultadoFase { Exito = true, Detalle = "0 tokens" },
                    new ResultadoFase { Exito = false, Detalle = "La jugada está vacía." },
                    ResultadoFase.NoEvaluada,
                    "Escribe una jugada, por ejemplo d5 A1 c-5.");

            if (!lex.EsValido)
                return Rechazo(texto, Fase.Lexica, lex.PosicionError,
                    new ResultadoFase { Exito = false, Detalle = lex.MensajeError },
                    ResultadoFase.NoEvaluada, ResultadoFase.NoEvaluada,
                    lex.MensajeError);

            var okLex = new ResultadoFase { Exito = true, Detalle = lex.Resumen };

            // Fase 2 · Sintáctico (M3)
            var sin = new M3_Sintactico(lex.Tokens).AnalizarEntrada();
            if (!sin.EsValido)
                return Rechazo(texto, Fase.Sintactica, sin.PosicionError,
                    okLex,
                    new ResultadoFase { Exito = false, Detalle = sin.MensajeError },
                    ResultadoFase.NoEvaluada,
                    sin.MensajeError);

            var entrada = sin.Arbol!;
            var okSin = new ResultadoFase { Exito = true, Detalle = entrada.Derivacion };

            // Fase 3 · Semántico (M4) sobre una copia del estado (M5)
            var trabajo = _estado.Clonar();
            int posDado = _dado.Posicion;
            ResultadoSemantico sem = entrada.CierreColor != null
                ? M4_Semantico.ValidarCierre(entrada.CierreColor, trabajo, _salida.Cierre.HasValue)
                : M4_Semantico.ValidarYAplicar(entrada.Tirada!, trabajo, _dado);

            if (!sem.EsValido)
            {
                _dado.Restaurar(posDado);
                return Rechazo(texto, Fase.Semantica, null,
                    okLex, okSin,
                    new ResultadoFase { Exito = false, Detalle = sem.Mensaje },
                    sem.Mensaje);
            }

            // Confirmación conjunta: estado, bitácora, pila para deshacer y estadísticas (M6).
            var previo = _estado;
            char color = previo.ColorActivo;
            int ronda = previo.RondaActual;

            _salida.GuardarParaDeshacer(previo);
            if (sem.Accion == TipoAccion.Cierre)
            {
                _salida.RegistrarCierre(entrada.CierreColor!.Lexema[0]);
            }
            else
            {
                _salida.Registrar(ronda, color, sem.JugadaRegistrada);
                _salida.Estadisticas.Aceptadas++;
                if (sem.Accion == TipoAccion.Captura) _salida.Estadisticas.Capturas++;
                if (trabajo.Ganador.HasValue && !_salida.Cierre.HasValue)
                    _salida.RegistrarCierre(trabajo.Ganador.Value);   // La interfaz registra el cierre "# color".
            }

            trabajo.Version = previo.Version + 1;
            _estado = trabajo;

            return new ResultadoJugada
            {
                Entrada = texto,
                Aceptada = true,
                Lexico = okLex,
                Sintactico = okSin,
                Semantico = new ResultadoFase { Exito = true, Detalle = sem.Mensaje },
                Mensaje = $"{sem.Efecto} {DescribirPendiente(color)}".Trim(),
                JugadaRegistrada = sem.JugadaRegistrada,
                Accion = sem.Accion,
                Ficha = sem.Ficha,
                Ruta = sem.Ruta,
                FichaCapturada = sem.FichaCapturada,
                NuevoDado = _dado.Posicion != posDado,
                Ganador = _estado.Ganador,
                Version = _estado.Version
            };
        }

        /// <summary>Restaura el último estado confirmado y su recurso publicado; no genera otro dado.</summary>
        public bool Deshacer()
        {
            var previo = _salida.Deshacer();
            if (previo == null) return false;

            int version = _estado.Version + 1;
            _estado = previo.Clonar();
            _estado.Version = version;
            _dado.Restaurar(_estado.PosicionDado);
            return true;
        }

        /// <summary>Guarda el registro textual de rondas, turnos y tiradas.</summary>
        public void ExportarHistorial(string ruta) => _salida.Exportar(ruta);

        /// <summary>Texto para el recuadro «Resultado» sobre lo que queda pendiente después de una jugada.</summary>
        public string DescribirPendiente(char colorQueJugo)
        {
            var e = _estado;
            if (e.Ganador.HasValue)
                return $"¡{Constantes.NombreColor(e.Ganador.Value)} llevó sus cuatro fichas a la meta!";
            if (e.BonoPendiente.HasValue)
                return e.TiradaExtra
                    ? $"Pendiente: bono {e.BonoPendiente} y otra tirada."
                    : $"Pendiente: bono {e.BonoPendiente}.";
            if (e.ColorActivo == colorQueJugo && e.DadoPublicado.HasValue)
                return $"{Constantes.NombreColor(colorQueJugo)} tiene otra tirada: d{e.DadoPublicado}.";
            return $"Turno de {Constantes.NombreColor(e.ColorActivo).ToLowerInvariant()}: d{e.DadoPublicado}.";
        }

        // ------------------------------------------------------------------
        // Herramientas para pruebas controladas (panel oculto y MSTest).
        // ------------------------------------------------------------------

        /// <summary>Reemplaza el dado publicado. No hace nada si hay bono pendiente o ganador.</summary>
        public bool ForzarDadoPublicado(int valor)
        {
            if (_estado.BonoPendiente.HasValue || _estado.Ganador.HasValue || !_estado.DadoPublicado.HasValue)
                return false;
            _dado.ReemplazarPublicado(_estado, valor);
            _estado.Version++;
            return true;
        }

        /// <summary>Empieza desde un estado preparado (para repetir capturas, barreras o llegadas sin jugar desde cero).</summary>
        public void CargarEstado(M5_Estado estado, int? dadoForzado = null, int? semilla = null)
        {
            int version = _estado.Version + 1;
            _dado = new M0_Dado(semilla);
            _estado = estado.Clonar();
            _estado.Version = version;
            _salida.Reiniciar();
            if (!_estado.DadoPublicado.HasValue && !_estado.BonoPendiente.HasValue && !_estado.Ganador.HasValue)
            {
                if (dadoForzado.HasValue) _dado.Forzar(dadoForzado.Value);
                _dado.Lanzar(_estado);
            }
        }

        private ResultadoJugada Rechazo(string texto, Fase fase, int? pos, ResultadoFase lex, ResultadoFase sin,
            ResultadoFase sem, string mensaje)
        {
            switch (fase)
            {
                case Fase.Lexica: _salida.Estadisticas.RechazosLexicos++; break;
                case Fase.Sintactica: _salida.Estadisticas.RechazosSintacticos++; break;
                case Fase.Semantica: _salida.Estadisticas.RechazosSemanticos++; break;
            }

            return new ResultadoJugada
            {
                Entrada = texto,
                Aceptada = false,
                FaseFallida = fase,
                PosicionError = pos,
                Lexico = lex,
                Sintactico = sin,
                Semantico = sem,
                Mensaje = mensaje,
                Version = _estado.Version
            };
        }
    }
}
